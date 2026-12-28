using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도감 제목 밑의 전구 줄. 찾은 아이템 하나에 전구 하나가 켜진다.
    public sealed class CodexBulbRowView : MonoBehaviour
    {
        [SerializeField] private Image[] _bulbs;
        [SerializeField] private Sprite _litBulb;
        [SerializeField] private Sprite _unlitBulb;
        [SerializeField, Min(1f)] private float _popScale = 1.8f;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.35f;

        private Sequence _lighting;

        public void ShowLit(int litCount)
        {
            _lighting?.Kill(true);
            for (int bulbIndex = 0; bulbIndex < _bulbs.Length; bulbIndex++)
            {
                _bulbs[bulbIndex].sprite = bulbIndex < litCount ? _litBulb : _unlitBulb;
            }
        }

        public void LightUpOneByOne(int litCount, float firstDelay, float interval)
        {
            ShowLit(0);
            _lighting = DOTween.Sequence().SetUpdate(true);
            for (int bulbIndex = 0; bulbIndex < Mathf.Min(litCount, _bulbs.Length); bulbIndex++)
            {
                Image bulb = _bulbs[bulbIndex];
                float litTime = firstDelay + (bulbIndex * interval);
                _lighting.InsertCallback(litTime, () => bulb.sprite = _litBulb);
                _lighting.Insert(litTime, ScalePulse.PlayBounce(bulb.transform, 1f, _popScale, _popSeconds));
            }
        }

        private void OnDisable()
        {
            _lighting?.Kill(true);
        }
    }
}
