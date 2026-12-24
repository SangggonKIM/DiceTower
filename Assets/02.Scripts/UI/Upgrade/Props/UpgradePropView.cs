using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 강화 칸 왼쪽의 소품. 강화할 때마다 한 번 반응하고, 연달아 강화하면 처음부터 다시 반응한다.
    public abstract class UpgradePropView : MonoBehaviour
    {
        private Sequence _reacting;

        public void React()
        {
            _reacting?.Kill();
            ReturnToRest();
            _reacting = CreateReaction().SetUpdate(true);
        }

        protected abstract Sequence CreateReaction();

        protected abstract void ReturnToRest();

        private void OnDisable()
        {
            _reacting?.Kill();
            ReturnToRest();
        }
    }
}
