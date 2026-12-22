using UnityEngine;

namespace Game.Common
{
    // 의존성 주입(Construct)과 OnEnable 순서가 씬마다 달라도, 둘 다 갖춰졌을 때 한 번만 구독하게 한다.
    public abstract class ViewBase : MonoBehaviour
    {
        private bool _isBound;
        private bool _isSubscribed;

        protected void CompleteBinding()
        {
            _isBound = true;
            TrySubscribe();
        }

        protected abstract void Subscribe();

        protected abstract void Unsubscribe();

        private void OnEnable()
        {
            TrySubscribe();
        }

        private void OnDisable()
        {
            if (!_isSubscribed)
            {
                return;
            }

            Unsubscribe();
            _isSubscribed = false;
        }

        private void TrySubscribe()
        {
            if (!_isBound || _isSubscribed || !isActiveAndEnabled)
            {
                return;
            }

            Subscribe();
            _isSubscribed = true;
        }
    }
}
