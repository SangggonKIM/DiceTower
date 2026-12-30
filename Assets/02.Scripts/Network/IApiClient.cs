using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Game.Network
{
    // 저장 데이터와 테이블을 JSON 문자열로 주고받는 이유: Network가 게임 데이터 구조를 몰라도 되고,
    // 저장 재시도 시 호출부가 그 시점의 최신 상태로 다시 직렬화할 수 있다.
    public interface IApiClient
    {
        bool IsLoggedIn { get; }

        Task<ApiResult<AuthSession>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default);

        // 가입되지 않은 이메일은 AccountNotFound, 비밀번호가 틀리면 InvalidCredentials.
        Task<ApiResult<AuthSession>> LoginAsync(string email, string password, CancellationToken cancellationToken = default);

        // 처음 보는 게스트 번호면 계정을 만들고, 이미 있으면 그 계정으로 들어간다.
        Task<ApiResult<AuthSession>> LoginAsGuestAsync(string guestId, CancellationToken cancellationToken = default);

        // 키별 JSON 원문. 요청한 키가 하나라도 없으면 실패로 돌려준다(기본값으로 대체하지 않는다).
        Task<ApiResult<IReadOnlyDictionary<string, string>>> GetTablesAsync(IReadOnlyList<string> keys, CancellationToken cancellationToken = default);

        // 저장 기록이 없는 신규 유저는 성공 + null.
        Task<ApiResult<string>> LoadUserDataAsync(CancellationToken cancellationToken = default);

        Task<ApiResult> SaveUserDataAsync(string saveJson, CancellationToken cancellationToken = default);
    }
}
