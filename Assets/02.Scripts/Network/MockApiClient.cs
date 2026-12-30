using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Game.Network
{
    // 실패 형태(에러 코드, 신규 유저 null)를 PlayFabApiClient와 같게 맞춰야 전환해도 호출부가 그대로 동작한다.
    // SaveData는 새로고침 후 이어하기를 오프라인으로 확인하려고 PlayerPrefs에 둔다.
    // 계정은 메모리에만 두어 처음 로그인하면 AccountNotFound → 자동 가입 흐름을 탄다. 가입된 이메일은 아무 비밀번호나 통과하고 비밀번호는 저장하지 않는다.
    public sealed class MockApiClient : IApiClient
    {
        private const string TablesFolder = "MockTables/";
        private const string SaveKeyPrefix = "Mock_SaveData_";

        // 응답을 바로 주면 로딩 표시·버튼 연타 방지 같은 비동기 UI 흐름을 확인할 수 없어서 지연을 넣는다.
        private const float LatencySeconds = 0.3f;

        private readonly HashSet<string> _registeredEmails = new HashSet<string>();

        private AuthSession _session;

        public bool IsLoggedIn
        {
            get { return _session != null; }
        }

        public async Task<ApiResult<AuthSession>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "이메일과 비밀번호를 입력해야 합니다.");
            }

            if (!_registeredEmails.Add(email))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.EmailTaken, "이미 사용 중인 이메일입니다. (Mock)");
            }

            _session = CreateSession(email);
            return ApiResult<AuthSession>.Ok(_session);
        }

        public async Task<ApiResult<AuthSession>> LoginAsync(string email, string password, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(password))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "이메일과 비밀번호를 입력해야 합니다.");
            }

            if (!_registeredEmails.Contains(email))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.AccountNotFound, "가입되지 않은 이메일입니다. (Mock)");
            }

            _session = CreateSession(email);
            return ApiResult<AuthSession>.Ok(_session);
        }

        public async Task<ApiResult<AuthSession>> LoginAsGuestAsync(string guestId, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (string.IsNullOrEmpty(guestId))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "게스트 번호가 비어 있습니다.");
            }

            _session = new AuthSession("mock-guest-" + guestId, string.Empty);
            return ApiResult<AuthSession>.Ok(_session);
        }

        public async Task<ApiResult<IReadOnlyDictionary<string, string>>> GetTablesAsync(IReadOnlyList<string> keys, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (keys == null || keys.Count == 0)
            {
                return ApiResult<IReadOnlyDictionary<string, string>>.Fail(ApiErrorCode.InvalidInput, "요청할 테이블 키가 없습니다.");
            }

            var tables = new Dictionary<string, string>(keys.Count);
            var missing = new List<string>();
            foreach (string key in keys)
            {
                TextAsset asset = Resources.Load<TextAsset>(TablesFolder + key);
                if (asset != null && !string.IsNullOrEmpty(asset.text))
                {
                    tables[key] = asset.text;
                }
                else
                {
                    missing.Add(key);
                }
            }

            if (missing.Count > 0)
            {
                return ApiResult<IReadOnlyDictionary<string, string>>.Fail(ApiErrorCode.DataNotFound, "Resources/" + TablesFolder + "에 테이블이 없습니다: " + string.Join(", ", missing));
            }

            return ApiResult<IReadOnlyDictionary<string, string>>.Ok(tables);
        }

        public async Task<ApiResult<string>> LoadUserDataAsync(CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (!IsLoggedIn)
            {
                return ApiResult<string>.Fail(ApiErrorCode.NotLoggedIn, "로그인 후 불러올 수 있습니다.");
            }

            string json = PlayerPrefs.GetString(SaveKey(), string.Empty);
            return ApiResult<string>.Ok(string.IsNullOrEmpty(json) ? null : json);
        }

        public async Task<ApiResult> SaveUserDataAsync(string saveJson, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (string.IsNullOrEmpty(saveJson))
            {
                return ApiResult.Fail(ApiErrorCode.InvalidInput, "저장할 데이터가 비어 있습니다.");
            }

            if (!IsLoggedIn)
            {
                return ApiResult.Fail(ApiErrorCode.NotLoggedIn, "로그인 후 저장할 수 있습니다.");
            }

            PlayerPrefs.SetString(SaveKey(), saveJson);

            // WebGL은 Save()를 불러야 IndexedDB에 기록된다.
            PlayerPrefs.Save();
            return ApiResult.Ok();
        }

        private static AuthSession CreateSession(string email)
        {
            return new AuthSession("mock-" + email, email);
        }

        private static async Task SimulateLatencyAsync(CancellationToken cancellationToken)
        {
            // 히트스톱/배속과 무관하게 실제 시간으로 기다린다(PlayFabAsync와 같은 이유).
            float deadline = Time.realtimeSinceStartup + LatencySeconds;
            while (Time.realtimeSinceStartup < deadline)
            {
                await Awaitable.NextFrameAsync(cancellationToken);
            }
        }

        private string SaveKey()
        {
            return SaveKeyPrefix + _session.PlayerId;
        }
    }
}
