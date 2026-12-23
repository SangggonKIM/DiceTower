using System.Collections.Generic;
using System.Text;
using Game.Common;
using Game.Core;
using Game.Outgame.Augment;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 기획서 11절: 왼쪽 패널의 다음 증강까지 진행 바(로그 스케일)와 보유 증강 목록.
    public sealed class AugmentProgressView : ViewBase
    {
        private const string NextThresholdPrefix = "다음 ";
        private const string StackPrefix = " x";
        private const string NoAugmentLabel = "-";
        private const int SingleStack = 1;
        private const string ListSeparator = ", ";

        [SerializeField] private Image _progressFill;
        [SerializeField] private TMP_Text _nextThresholdText;
        [SerializeField] private TMP_Text _ownedAugmentsText;

        private readonly StringBuilder _ownedListBuilder = new StringBuilder();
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
            _ownedAugmentsText.text = BuildOwnedList();
        }

        private string BuildOwnedList()
        {
            var stackCountById = new Dictionary<string, int>();
            var orderedIds = new List<string>();
            foreach (string augmentId in _augmentManager.OwnedAugmentIds)
            {
                if (!stackCountById.TryGetValue(augmentId, out int stackCount))
                {
                    orderedIds.Add(augmentId);
                }

                stackCountById[augmentId] = stackCount + 1;
            }

            if (orderedIds.Count == 0)
            {
                return NoAugmentLabel;
            }

            _ownedListBuilder.Clear();
            foreach (string augmentId in orderedIds)
            {
                if (_ownedListBuilder.Length > 0)
                {
                    _ownedListBuilder.Append(ListSeparator);
                }

                _ownedListBuilder.Append(_augmentManager.FindAugment(augmentId).Name);
                if (stackCountById[augmentId] > SingleStack)
                {
                    _ownedListBuilder.Append(StackPrefix).Append(stackCountById[augmentId]);
                }
            }

            return _ownedListBuilder.ToString();
        }
    }
}
