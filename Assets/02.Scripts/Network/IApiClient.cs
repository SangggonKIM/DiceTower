using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Game.Network
{
    // 서버 접근의 유일한 경계. PlayFabApiClient / MockApiClient가 구현하고, 전환은 USE_MOCK_API 한 곳에서 한다.
    // 저장 데이터와 테이블을 JSON 문자열로 주고받는 이유: Network가 게임 데이터 구조를 몰라도 되고,
    // 저장 재시도 시 호출부가 그 시점의 최신 상태로 다시 직렬화할 수 있다.
    public interface IApiClient
    {
        bool IsLoggedIn { get; }

        Task<ApiResult<AuthSession>> RegisterAsync(string username, string email, string password, CancellationToken cancellationToken = default);

        Task<ApiResult<AuthSession>> LoginAsync(string username, string password, CancellationToken cancellationToken = default);

        // 키별 JSON 원문. 요청한 키가 하나라도 없으면 실패로 돌려준다(기본값으로 대체하지 않는다).
        Task<ApiResult<IReadOnlyDictionary<string, string>>> GetTablesAsync(IReadOnlyList<string> keys, CancellationToken cancellationToken = default);

        // 저장 기록이 없는 신규 유저는 성공 + null.
        Task<ApiResult<string>> LoadUserDataAsync(CancellationToken cancellationToken = default);

        Task<ApiResult> SaveUserDataAsync(string saveJson, CancellationToken cancellationToken = default);
    }
}
