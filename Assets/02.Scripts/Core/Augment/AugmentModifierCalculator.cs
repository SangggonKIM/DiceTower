using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 증강은 선택할 때만 바뀌고 개수가 적어서, 캐시 없이 필요할 때마다 다시 계산한다.
    public sealed class AugmentModifierCalculator : IAugmentModifierSource
    {
        private readonly GameState _state;
        private readonly Dictionary<string, AugmentRow> _augmentById = new Dictionary<string, AugmentRow>();
        private readonly AugmentEffectRegistry _effectRegistry;

        public AugmentModifierCalculator(GameState state, AugmentTable augmentTable, AugmentEffectRegistry effectRegistry)
        {
            _state = state;
            _effectRegistry = effectRegistry;
            foreach (AugmentRow augment in augmentTable.Augments)
            {
                _augmentById[augment.Id] = augment;
            }
        }

        public AugmentModifiers CalculateModifiers()
        {
            var modifiers = new AugmentModifiers();
            foreach (KeyValuePair<string, int> owned in CountOwnedAugments())
            {
                AugmentRow augment = FindAugment(owned.Key);
                _effectRegistry.FindEffect(augment).Apply(augment, owned.Value, modifiers);
            }

            return modifiers;
        }

        private Dictionary<string, int> CountOwnedAugments()
        {
            var stackCountById = new Dictionary<string, int>();
            foreach (string augmentId in _state.AugmentIds)
            {
                stackCountById.TryGetValue(augmentId, out int stackCount);
                stackCountById[augmentId] = stackCount + 1;
            }

            return stackCountById;
        }

        private AugmentRow FindAugment(string augmentId)
        {
            if (!_augmentById.TryGetValue(augmentId, out AugmentRow augment))
            {
                throw new InvalidOperationException($"AugmentTable에 없는 보유 증강: {augmentId}");
            }

            return augment;
        }
    }
}
