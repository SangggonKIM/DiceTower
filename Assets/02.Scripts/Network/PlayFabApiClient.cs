using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PlayFab;
using PlayFab.ClientModels;

namespace Game.Network
{
    // IApiClient의 PlayFab 구현. TitleId는 PlayFabSharedSettings 에셋에서 읽는다(시크릿 키는 쓰지 않는다).
    // 재시도는 읽기(GetTables, LoadUserData)에만 한다. 로그인/가입/저장은 중복 처리나 오래된 데이터 덮어쓰기를 피하려고 1회만 보낸다.
    public sealed class PlayFabApiClient : IApiClient
    {
        private const string SaveDataKey = "SaveData";
        private const int ReadRetryCount = 2;
        private const int NoRetry = 0;

        public bool IsLoggedIn
        {
            get { return PlayFabClientAPI.IsClientLoggedIn(); }
        }

        public async Task<ApiResult<AuthSession>> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "아이디와 비밀번호를 입력해야 합니다.");
            }

            bool hasEmail = !string.IsNullOrWhiteSpace(email);
            var request = new RegisterPlayFabUserRequest
            {
                Username = username,
                Email = hasEmail ? email : null,
                Password = password,
                RequireBothUsernameAndEmail = hasEmail,
            };

            ApiResult<RegisterPlayFabUserResult> result = await PlayFabAsync.CallAsync<RegisterPlayFabUserRequest, RegisterPlayFabUserResult>(
                (req, ok, fail) => PlayFabClientAPI.RegisterPlayFabUser(req, ok, fail),
                request,
                NoRetry,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return ApiResult<AuthSession>.Fail(result.ErrorCode, result.Message);
            }

            string registeredName = string.IsNullOrEmpty(result.Value.Username) ? username : result.Value.Username;
            return ApiResult<AuthSession>.Ok(new AuthSession(result.Value.PlayFabId, registeredName));
        }

        public async Task<ApiResult<AuthSession>> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "아이디와 비밀번호를 입력해야 합니다.");
            }

            var request = new LoginWithPlayFabRequest
            {
                Username = username,
                Password = password,
            };

            ApiResult<LoginResult> result = await PlayFabAsync.CallAsync<LoginWithPlayFabRequest, LoginResult>(
                (req, ok, fail) => PlayFabClientAPI.LoginWithPlayFab(req, ok, fail),
                request,
                NoRetry,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return ApiResult<AuthSession>.Fail(result.ErrorCode, result.Message);
            }

            // LoginResult에는 사용자명이 없어서 입력값을 그대로 쓴다.
            return ApiResult<AuthSession>.Ok(new AuthSession(result.Value.PlayFabId, username));
        }

        public async Task<ApiResult<IReadOnlyDictionary<string, string>>> GetTablesAsync(IReadOnlyList<string> keys, CancellationToken cancellationToken = default)
        {
            if (keys == null || keys.Count == 0)
            {
                return ApiResult<IReadOnlyDictionary<string, string>>.Fail(ApiErrorCode.InvalidInput, "요청할 테이블 키가 없습니다.");
            }

            var request = new GetTitleDataRequest { Keys = new List<string>(keys) };

            ApiResult<GetTitleDataResult> result = await PlayFabAsync.CallAsync<GetTitleDataRequest, GetTitleDataResult>(
                (req, ok, fail) => PlayFabClientAPI.GetTitleData(req, ok, fail),
                request,
                ReadRetryCount,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return ApiResult<IReadOnlyDictionary<string, string>>.Fail(result.ErrorCode, result.Message);
            }

            // 키가 하나라도 없으면 기본값으로 대체하지 않고 실패로 돌려 부팅 에러로 처리하게 한다.
            Dictionary<string, string> data = result.Value.Data ?? new Dictionary<string, string>();
            var tables = new Dictionary<string, string>(keys.Count);
            var missing = new List<string>();
            foreach (string key in keys)
            {
                if (data.TryGetValue(key, out string json) && !string.IsNullOrEmpty(json))
                {
                    tables[key] = json;
                }
                else
                {
                    missing.Add(key);
                }
            }

            if (missing.Count > 0)
            {
                return ApiResult<IReadOnlyDictionary<string, string>>.Fail(ApiErrorCode.DataNotFound, "Title Data에 테이블이 없습니다: " + string.Join(", ", missing));
            }

            return ApiResult<IReadOnlyDictionary<string, string>>.Ok(tables);
        }

        public async Task<ApiResult<string>> LoadUserDataAsync(CancellationToken cancellationToken = default)
        {
            if (!IsLoggedIn)
            {
                return ApiResult<string>.Fail(ApiErrorCode.NotLoggedIn, "로그인 후 불러올 수 있습니다.");
            }

            var request = new GetUserDataRequest { Keys = new List<string> { SaveDataKey } };

            ApiResult<GetUserDataResult> result = await PlayFabAsync.CallAsync<GetUserDataRequest, GetUserDataResult>(
                (req, ok, fail) => PlayFabClientAPI.GetUserData(req, ok, fail),
                request,
                ReadRetryCount,
                cancellationToken);

            if (!result.IsSuccess)
            {
                return ApiResult<string>.Fail(result.ErrorCode, result.Message);
            }

            // 신규 유저는 저장 기록이 없으므로 성공 + null (IApiClient 약속)
            if (result.Value.Data == null || !result.Value.Data.TryGetValue(SaveDataKey, out UserDataRecord record) || string.IsNullOrEmpty(record.Value))
            {
                return ApiResult<string>.Ok(null);
            }

            return ApiResult<string>.Ok(record.Value);
        }

        public async Task<ApiResult> SaveUserDataAsync(string saveJson, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(saveJson))
            {
                return ApiResult.Fail(ApiErrorCode.InvalidInput, "저장할 데이터가 비어 있습니다.");
            }

            if (!IsLoggedIn)
            {
                return ApiResult.Fail(ApiErrorCode.NotLoggedIn, "로그인 후 저장할 수 있습니다.");
            }

            var request = new UpdateUserDataRequest
            {
                Data = new Dictionary<string, string> { { SaveDataKey, saveJson } },
                Permission = UserDataPermission.Private,
            };

            ApiResult<UpdateUserDataResult> result = await PlayFabAsync.CallAsync<UpdateUserDataRequest, UpdateUserDataResult>(
                (req, ok, fail) => PlayFabClientAPI.UpdateUserData(req, ok, fail),
                request,
                NoRetry,
                cancellationToken);

            return result.IsSuccess ? ApiResult.Ok() : ApiResult.Fail(result.ErrorCode, result.Message);
        }
    }
}
