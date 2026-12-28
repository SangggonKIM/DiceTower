using UnityEngine;

namespace Game.UI
{
    // 점수판 카드를 매단 스프링. 카드가 내려가거나 커지면 늘어나고, 올라가면 눌리고, 기울면 따라 흔들린다.
    public sealed class CardSpringView : MonoBehaviour
    {
        private const float ShortestLength = 0.4f;

        [SerializeField] private RectTransform _cardBody;
        [Tooltip("카드가 1만큼 내려갈 때 늘어나는 비율.")]
        [SerializeField] private float _stretchPerDrop = 0.09f;
        [Tooltip("카드가 튕겨 커진 만큼 따라 늘어나는 비율.")]
        [SerializeField] private float _stretchPerScale = 1.5f;
        [SerializeField] private float _swayRatio = 0.8f;

        // 카드를 움직이는 트윈이 모두 끝난 뒤에 따라가야 한 프레임 늦지 않는다.
        private void LateUpdate()
        {
            float stretch = -_cardBody.anchoredPosition.y * _stretchPerDrop + (_cardBody.localScale.y - 1f) * _stretchPerScale;
            transform.localScale = new Vector3(1f, Mathf.Max(ShortestLength, 1f + stretch), 1f);
            transform.localRotation = Quaternion.SlerpUnclamped(Quaternion.identity, _cardBody.localRotation, _swayRatio);
        }
    }
}
