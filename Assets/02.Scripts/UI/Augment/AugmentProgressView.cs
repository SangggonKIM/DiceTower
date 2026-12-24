using Game.Common;
using Game.Core;
using Game.Outgame.Augment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 11절: 왼쪽 패널의 다음 증강까지 진행 바(로그 스케일).
    public sealed class AugmentProgressView : ViewBase
    {
        private const string NextThresholdPrefix = "다음 ";

        [SerializeField] private Image _progressFill;
        [SerializeField] private TMP_Text _nextThresholdText;

        private AugmentManager _augmentManager;

        public void Construct(AugmentManager augmentManager)
        {
            _augmentManager = augmentManager;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _augmentManager.OnProgressChanged += RenderProgress;
            RenderProgress();
        }

        protected override void Unsubscribe()
        {
            _augmentManager.OnProgressChanged -= RenderProgress;
        }

        private void RenderProgress()
        {
            AugmentProgress progress = _augmentManager.CalculateProgress();
            _progressFill.fillAmount = (float)progress.ProgressRatio;
            _nextThresholdText.text = NextThresholdPrefix + NumberFormatter.Format(progress.NextThreshold);
        }
    }
}
