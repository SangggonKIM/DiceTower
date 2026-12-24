using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // COMBO+: 겹쳐 있던 카드가 부채꼴로 활짝 펼쳐졌다 모인다.
    public sealed class CardFanPropView : UpgradePropView
    {
        [Tooltip("왼쪽 카드부터 차례로. 피벗이 아래쪽 가운데여야 부채꼴로 펼쳐진다.")]
        [SerializeField] private RectTransform[] _cards;
        [SerializeField] private float _restDegrees = 14f;
        [SerializeField] private float _spreadDegrees = 38f;
        [SerializeField, Min(0.01f)] private float _spreadSeconds = 0.12f;
        [SerializeField, Min(0.01f)] private float _gatherSeconds = 0.15f;

        protected override Sequence CreateReaction()
        {
            return DOTween.Sequence()
                .Append(ValueTween.Create(_restDegrees, _spreadDegrees, _spreadSeconds, Fan).SetEase(Ease.OutBack))
                .Append(ValueTween.Create(_spreadDegrees, _restDegrees, _gatherSeconds, Fan).SetEase(Ease.InOutQuad));
        }

        protected override void ReturnToRest()
        {
            Fan(_restDegrees);
        }

        // 가운데 카드는 서 있고 양옆 카드가 degrees만큼 벌어진다.
        private void Fan(float degrees)
        {
            float centerOrder = (_cards.Length - 1) * 0.5f;
            for (int cardOrder = 0; cardOrder < _cards.Length; cardOrder++)
            {
                float side = (centerOrder - cardOrder) / centerOrder;
                _cards[cardOrder].localRotation = Quaternion.Euler(0f, 0f, side * degrees);
            }
        }
    }
}
