using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 카드의 뒷면과 앞면. 앞면은 그림 속 움직임을 되풀이한다.
    public sealed class AugmentCardFaceView : MonoBehaviour
    {
        [SerializeField] private AugmentCardFeelData _feel;
        [SerializeField] private Image _face;
        [SerializeField] private Image _shadow;
        [SerializeField] private Sprite _back;

        private AugmentCardArt _art;
        private float _shownSeconds;

        public bool IsFrontShown { get; private set; }

        public void ShowBack(AugmentCardArt art)
        {
            _art = art;
            IsFrontShown = false;
            _face.sprite = _back;
            _shadow.sprite = _back;
        }

        public void ShowFront()
        {
            IsFrontShown = true;
            _shownSeconds = 0f;
            _face.sprite = _art.CardSprite;
            _shadow.sprite = _art.CardSprite;
        }

        private void Update()
        {
            if (!IsFrontShown)
            {
                return;
            }

            _shownSeconds += Time.unscaledDeltaTime;
            _face.sprite = _art.LoopFrameAt(_shownSeconds * _feel.LoopFramesPerSecond);
        }
    }
}
