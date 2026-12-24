using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using Game.Outgame.Augment;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 기획서 11절 보유 증강 칸. 가진 증강은 지금 적용되는 효과 크기를 함께 보이고, 마우스를 올리면 이름·설명을 보여 준다.
    public sealed class AugmentCollectionView : ViewBase
    {
        private const string MultiplierPrefix = "x";
        private const string PointsPrefix = "+";
        private const string OwnedPrefix = "보유 ";
        private const string OwnedSuffix = "개, 지금 효과 ";
        private const string MissingLabel = "아직 없음";

        [SerializeField] private AugmentSlotView _slotPrefab;
        [SerializeField] private Transform _slotParent;
        [SerializeField] private GameObject _tooltipRoot;
        [SerializeField] private TMP_Text _tooltipText;

        private readonly List<AugmentSlotView> _slots = new List<AugmentSlotView>();
        private AugmentManager _augmentManager;
        private GameState _state;
        private AugmentRow _hoveredAugment;

        public void Construct(AugmentManager augmentManager, IAugmentIconLookup iconLookup, GameState state)
        {
            _augmentManager = augmentManager;
            _state = state;
            foreach (AugmentRow augment in _augmentManager.AllAugments)
            {
                AugmentSlotView slot = Instantiate(_slotPrefab, _slotParent); // allow-instantiate: 테이블의 증강 수만큼 한 번만 만든다
                slot.Bind(augment, iconLookup.FindIcon(augment), ShowTooltip);
                _slots.Add(slot);
            }

            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _state.OnAugmentAdded += PopAddedSlot;
            RenderSlots();
        }

        protected override void Unsubscribe()
        {
            _state.OnAugmentAdded -= PopAddedSlot;
        }

        private void PopAddedSlot(string augmentId)
        {
            RenderSlots();
            foreach (AugmentSlotView slot in _slots)
            {
                if (slot.Augment.Id == augmentId)
                {
                    slot.Pop();
                }
            }
        }

        private void RenderSlots()
        {
            foreach (AugmentSlotView slot in _slots)
            {
                if (_augmentManager.CountStacks(slot.Augment.Id) > 0)
                {
                    slot.RenderOwned(BuildEffectLabel(slot.Augment));
                }
                else
                {
                    slot.RenderMissing();
                }
            }

            RefreshTooltip();
        }

        private string BuildEffectLabel(AugmentRow augment)
        {
            string prefix = augment.Effect == AugmentEffects.LuckySix ? PointsPrefix : MultiplierPrefix;
            return prefix + NumberFormatter.FormatMultiplier(_augmentManager.CalculateStackedValue(augment));
        }

        private void ShowTooltip(AugmentRow augment, bool isHovered)
        {
            _hoveredAugment = isHovered ? augment : null;
            RefreshTooltip();
        }

        private void RefreshTooltip()
        {
            _tooltipRoot.SetActive(_hoveredAugment != null);
            if (_hoveredAugment == null)
            {
                return;
            }

            int stackCount = _augmentManager.CountStacks(_hoveredAugment.Id);
            string ownedLine = stackCount > 0 ? OwnedPrefix + stackCount + OwnedSuffix + BuildEffectLabel(_hoveredAugment) : MissingLabel;
            _tooltipText.text = _hoveredAugment.Name + "\n" + _hoveredAugment.Description + "\n" + ownedLine;
        }
    }
}
