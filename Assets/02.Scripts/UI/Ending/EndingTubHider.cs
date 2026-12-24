using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 폭죽이 끝나고 클리어 통계가 뜨면 뒤에 비어 있는 주사위 통을 치우고, KEEP ROLLING으로 돌아가면 다시 세운다.
    public sealed class EndingTubHider : ViewBase
    {
        [SerializeField] private SpriteRenderer[] _glassSprites;
        [Tooltip("알파를 스스로 바꾸는 은은한 빛. 흐리게 할 수 없어 바로 끈다.")]
        [SerializeField] private SpriteRenderer[] _glowSprites;
        [SerializeField, Min(0f)] private float _fadeSeconds = 0.5f;

        private IEndingScreen _endingScreen;
        private float[] _glassAlphas;

        public void Construct(IEndingScreen endingScreen)
        {
            _endingScreen = endingScreen;
            _glassAlphas = System.Array.ConvertAll(_glassSprites, glass => glass.color.a);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _endingScreen.OnClearStatsShown += HideTub;
            _endingScreen.OnClosed += ShowTub;
        }

        protected override void Unsubscribe()
        {
            _endingScreen.OnClearStatsShown -= HideTub;
            _endingScreen.OnClosed -= ShowTub;
        }

        private void HideTub()
        {
            SetGlowEnabled(false);
            FadeGlass(0f);
        }

        private void ShowTub()
        {
            SetGlowEnabled(true);
            FadeGlass(1f);
        }

        private void FadeGlass(float ratio)
        {
            for (int glassIndex = 0; glassIndex < _glassSprites.Length; glassIndex++)
            {
                _glassSprites[glassIndex].DOKill();
                _glassSprites[glassIndex].DOFade(_glassAlphas[glassIndex] * ratio, _fadeSeconds).SetUpdate(true);
            }
        }

        private void SetGlowEnabled(bool isEnabled)
        {
            foreach (SpriteRenderer glow in _glowSprites)
            {
                glow.enabled = isEnabled;
            }
        }

        private void OnDestroy()
        {
            foreach (SpriteRenderer glass in _glassSprites)
            {
                glass.DOKill();
            }
        }
    }
}
