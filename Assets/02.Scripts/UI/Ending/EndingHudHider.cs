using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 엔딩(JACKPOT → 폭죽 → 클리어 통계) 동안 HUD 패널과 다른 팝업을 숨겨 폭죽과 클리어 화면만 보이게 한다.
    public sealed class EndingHudHider : ViewBase
    {
        private const float HiddenAlpha = 0f;
        private const float VisibleAlpha = 1f;

        [SerializeField] private CanvasGroup[] _hiddenDuringEnding;
        [Tooltip("골드 패널 밑 덮개처럼 HUD에 붙어 있지만 캔버스 밖(월드)에 그리는 그림.")]
        [SerializeField] private SpriteRenderer[] _spritesHiddenDuringEnding;
        [Tooltip("엔딩이 시작되면 닫고, 끝날 때까지 단축키로도 열리지 않게 할 창.")]
        [SerializeField] private PopupToggle[] _popupsLockedDuringEnding;
        [SerializeField] private float _fadeSeconds = 0.3f;

        private IEndingScreen _endingScreen;

        public void Construct(IEndingScreen endingScreen)
        {
            _endingScreen = endingScreen;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _endingScreen.OnEndingOpened += HideHud;
            _endingScreen.OnClosed += ShowHud;
        }

        protected override void Unsubscribe()
        {
            _endingScreen.OnEndingOpened -= HideHud;
            _endingScreen.OnClosed -= ShowHud;
        }

        private void HideHud()
        {
            FadeHud(HiddenAlpha);
            foreach (PopupToggle popup in _popupsLockedDuringEnding)
            {
                popup.Lock();
            }
        }

        private void ShowHud()
        {
            FadeHud(VisibleAlpha);
            foreach (PopupToggle popup in _popupsLockedDuringEnding)
            {
                popup.Unlock();
            }
        }

        // 엔딩은 히트스톱(시간 정지)으로 시작하므로 실제 시간으로 흐리게 한다.
        private void FadeHud(float alpha)
        {
            bool isVisible = alpha > HiddenAlpha;
            foreach (CanvasGroup hudGroup in _hiddenDuringEnding)
            {
                hudGroup.DOKill();
                hudGroup.blocksRaycasts = isVisible;
                hudGroup.interactable = isVisible;
                hudGroup.DOFade(alpha, _fadeSeconds).SetUpdate(true);
            }

            foreach (SpriteRenderer hudSprite in _spritesHiddenDuringEnding)
            {
                hudSprite.DOKill();
                hudSprite.DOFade(alpha, _fadeSeconds).SetUpdate(true);
            }
        }

        private void OnDestroy()
        {
            foreach (CanvasGroup hudGroup in _hiddenDuringEnding)
            {
                hudGroup.DOKill();
            }

            foreach (SpriteRenderer hudSprite in _spritesHiddenDuringEnding)
            {
                hudSprite.DOKill();
            }
        }
    }
}
