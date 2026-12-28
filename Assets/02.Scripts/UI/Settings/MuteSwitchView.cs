using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 음소거 스위치. 켜면 손잡이가 오른쪽으로 튕겨 가고 바닥에 빨간 불이 들어온다.
    public sealed class MuteSwitchView : MonoBehaviour
    {
        [SerializeField] private Image _track;
        [SerializeField] private Sprite _offTrack;
        [SerializeField] private Sprite _onTrack;
        [SerializeField] private RectTransform _knob;
        [SerializeField, Min(0f)] private float _knobReach = 34f;
        [SerializeField, Min(0.01f)] private float _flipSeconds = 0.22f;

        private Tween _flipping;

        public void Render(bool isOn)
        {
            _track.sprite = isOn ? _onTrack : _offTrack;
            var knobPosition = new Vector2(isOn ? _knobReach : -_knobReach, 0f);
            _flipping?.Kill();
            if (isActiveAndEnabled)
            {
                _flipping = _knob.DOAnchorPos(knobPosition, _flipSeconds).SetEase(Ease.OutBack).SetUpdate(true);
                return;
            }

            _knob.anchoredPosition = knobPosition;
        }

        private void OnDisable()
        {
            _flipping?.Complete();
        }
    }
}
