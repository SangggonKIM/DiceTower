using System;
using Game.Network;

namespace Game.UI
{
    // 결과가 정해질 때까지 통을 흔들고, 연결되면 777, 실패하면 에러 번호를 주사위로 보여 준다.
    public interface ILoginCinematic
    {
        event Action OnFinished;

        void BeginShaking();

        void RevealConnected();

        void RevealFailure(ApiErrorCode errorCode, Action onRevealed);

        void ReturnToForm(Action onReturned);
    }
}
