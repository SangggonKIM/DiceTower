using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Game.Network
{
    // 서버 없이 개발하기 위한 IApiClient 구현. 실패 형태(에러 코드, 신규 유저 null 등)는 PlayFabApiClient와 같게 맞춘다.
    // - 테이블: Resources/MockTables/<키>.json (실제 Title Data와 같은 스키마)
    // - SaveData: 새로고침 후 이어하기를 오프라인으로 확인하려고 계정별 PlayerPrefs에 둔다(개발용).
    // - 계정: 메모리에만 둔다. 비밀번호는 비교만 하고 어디에도 저장하지 않는다(로그인은 아무 비밀번호나 통과).
    public sealed class MockApiClient : IApiClient
    {
        private const string TablesFolder = "MockTables/";
        private const string SaveKeyPrefix = "Mock_SaveData_";

        // 응답을 바로 주면 로딩 표시·버튼 연타 방지 같은 비동기 UI 흐름을 확인할 수 없어서 지연을 넣는다.
        private const float LatencySeconds = 0.3f;

        private readonly HashSet<string> _registeredUsernames = new HashSet<string>();
        private readonly HashSet<string> _registeredEmails = new HashSet<string>();

        private AuthSession _session;

        public bool IsLoggedIn
        {
            get { return _session != null; }
        }

        public async Task<ApiResult<AuthSession>> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "아이디와 비밀번호를 입력해야 합니다.");
            }

            if (_registeredUsernames.Contains(username))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.UsernameTaken, "이미 사용 중인 아이디입니다. (Mock)");
            }

            bool hasEmail = !string.IsNullOrWhiteSpace(email);
            if (hasEmail && _registeredEmails.Contains(email))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.EmailTaken, "이미 사용 중인 이메일입니다. (Mock)");
            }

            _registeredUsernames.Add(username);
            if (hasEmail)
            {
                _registeredEmails.Add(email);
            }

            _session = CreateSession(username);
            return ApiResult<AuthSession>.Ok(_session);
        }

        public async Task<ApiResult<AuthSession>> LoginAsync(string username, string password, CancellationToken cancellationToken = default)
        {
            await SimulateLatencyAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                return ApiResult<AuthSession>.Fail(ApiErrorCode.InvalidInput, "아이디와 비밀번호를 입력해야 합니다.");
            }

            _session = CreateSession(username);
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

        private static AuthSession CreateSession(string username)
        {
            return new AuthSession("mock-" + username, username);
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
