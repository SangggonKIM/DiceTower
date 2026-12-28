using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 점수판 카드가 평소에 왼쪽부터 물결치듯 살짝 오르내린다.
    // 넘김과 튕김은 카드의 크기와 기울기를 쓰므로 여기서는 높이만 움직인다.
    public sealed class CardWaveView : MonoBehaviour
    {
        private const float FullTurn = Mathf.PI * 2f;

        [Tooltip("왼쪽 카드부터 차례로.")]
        [SerializeField] private RectTransform[] _cardBodies;
        [SerializeField] private float _waveHeight = 2f;
        [SerializeField] private float _waveSeconds = 2.4f;
        [Tooltip("옆 카드가 늦게 따라 움직이는 정도. 1이면 한 물결만큼 늦다.")]
        [SerializeField] private float _delayPerCard = 0.11f;

        private Tween _waving;

        private void OnEnable()
        {
            _waving = ValueTween.Create(0f, 1f, _waveSeconds, RaiseCards)
                .SetEase(Ease.Linear)
                .SetLoops(-1)
                .SetUpdate(true);
        }

        private void OnDisable()
        {
            _waving?.Kill();
            foreach (RectTransform cardBody in _cardBodies)
            {
                cardBody.anchoredPosition = Vector2.zero;
            }
        }

        private void RaiseCards(float progress)
        {
            for (int cardOrder = 0; cardOrder < _cardBodies.Length; cardOrder++)
            {
                float height = Mathf.Sin((progress - cardOrder * _delayPerCard) * FullTurn) * _waveHeight;
                _cardBodies[cardOrder].anchoredPosition = new Vector2(0f, height);
            }
        }
    }
}
