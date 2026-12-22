using System.Threading;
using System.Threading.Tasks;
using Game.Network;
using Game.Outgame.Auth;

namespace Game.Outgame.Boot
{
    public sealed class WaitForLoginUseCase : IBootStep
    {
        private readonly AuthManager _authManager;

        public WaitForLoginUseCase(AuthManager authManager)
        {
            _authManager = authManager;
        }

        public BootStep Step
        {
            get { return BootStep.Login; }
        }

        public async Task<ApiResult> RunAsync(CancellationToken cancellationToken)
        {
            await _authManager.WaitForLoginAsync(cancellationToken);
            return ApiResult.Ok();
        }
    }
}
