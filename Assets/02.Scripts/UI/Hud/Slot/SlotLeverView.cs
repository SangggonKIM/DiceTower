using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class SlotLeverView : MonoBehaviour
    {
        [SerializeField] private Image _lever;
        [Tooltip("위로 서 있는 모습부터 끝까지 당겨진 모습까지.")]
        [SerializeField] private Sprite[] _frames;
        [SerializeField, Min(0.01f)] private float _pullSeconds = 0.13f;
        [SerializeField, Min(0.01f)] private float _returnSeconds = 0.42f;

        private float _pull;
        private Tween _moving;

        private void OnDisable()
        {
            _moving?.Kill();
            ShowPull(0f);
        }

        public void Pull()
        {
            Move(1f, _pullSeconds, Ease.OutQuad);
        }

        public void LetGo()
        {
            Move(0f, _returnSeconds, Ease.OutBounce);
        }

        private void Move(float target, float seconds, Ease ease)
        {
            _moving?.Kill();
            _moving = ValueTween.Create(_pull, target, seconds, ShowPull).SetEase(ease).SetUpdate(true);
        }

        private void ShowPull(float pull)
        {
            _pull = pull;
            _lever.sprite = _frames[Mathf.RoundToInt(Mathf.Clamp01(pull) * (_frames.Length - 1))];
        }
    }
}
