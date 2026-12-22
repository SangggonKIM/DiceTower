using Game.UI;
using UnityEngine;

namespace Game.App
{
    // GameScene의 조립 지점. GameBootstrapper가 씬을 연 직후 부팅 결과를 넘겨 준다.
    public sealed class GameSceneComposer : MonoBehaviour
    {
        [SerializeField] private GoldView _goldView;

        public void Compose(GameSession session)
        {
            _goldView.Construct(session.State);
        }
    }
}
