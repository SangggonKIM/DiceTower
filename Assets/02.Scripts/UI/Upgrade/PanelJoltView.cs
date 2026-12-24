using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 도장이 찍힐 때 패널이 덜컥 흔들린다.
    public sealed class PanelJoltView : MonoBehaviour
    {
        [SerializeField] private RectTransform _panel;
        [Tooltip("차례로 옮겨 가는 어긋남(기준 해상도 px). 마지막에는 제자리로 돌아온다.")]
        [SerializeField] private Vector2[] _offsets = { new Vector2(0f, -4f), new Vector2(4f, 2f), new Vector2(-4f, 0f), new Vector2(2f, 0f) };
        [SerializeField, Min(0.01f)] private float _stepSeconds = 0.03f;

        private Vector2 _restPosition;
        private Sequence _jolting;

        public void Jolt()
        {
            _jolting?.Kill();
            _jolting = DOTween.Sequence().SetUpdate(true);
            foreach (Vector2 offset in _offsets)
            {
                _jolting.AppendCallback(() => _panel.anchoredPosition = _restPosition + offset)
                    .AppendInterval(_stepSeconds);
            }

            _jolting.OnKill(ReturnToRest);
        }

        private void Awake()
        {
            _restPosition = _panel.anchoredPosition;
        }

        private void OnDisable()
        {
            _jolting?.Kill();
        }

        private void ReturnToRest()
        {
            _panel.anchoredPosition = _restPosition;
        }
    }
}
