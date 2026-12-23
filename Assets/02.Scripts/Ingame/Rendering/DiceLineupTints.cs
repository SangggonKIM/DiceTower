using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 통 안 주사위의 색. 승급 연출을 기다리는 주사위는 승급 전 색을 유지한다.
    public sealed class DiceLineupTints
    {
        private readonly Dictionary<string, Color> _tintByDiceId = new Dictionary<string, Color>();
        private readonly Dictionary<int, Color> _heldTintByDie = new Dictionary<int, Color>();
        private List<Color> _currentTints = new List<Color>();
        private List<Color> _previousTints = new List<Color>();

        public void Apply(IReadOnlyList<DiceRow> lineup)
        {
            (_currentTints, _previousTints) = (_previousTints, _currentTints);
            _currentTints.Clear();
            foreach (DiceRow dice in lineup)
            {
                _currentTints.Add(FindTint(dice));
            }

            if (_currentTints.Count < _previousTints.Count)
            {
                _heldTintByDie.Clear();
            }
        }

        public Color TintOf(int dieIndex)
        {
            return _heldTintByDie.TryGetValue(dieIndex, out Color heldTint) ? heldTint : _currentTints[dieIndex];
        }

        public void HoldPrevious(int dieIndex)
        {
            if (dieIndex < _previousTints.Count && !_heldTintByDie.ContainsKey(dieIndex))
            {
                _heldTintByDie[dieIndex] = _previousTints[dieIndex];
            }
        }

        public void Release(int dieIndex)
        {
            _heldTintByDie.Remove(dieIndex);
        }

        private Color FindTint(DiceRow dice)
        {
            if (!_tintByDiceId.TryGetValue(dice.Id, out Color tint))
            {
                tint = ColorUtility.TryParseHtmlString(dice.Color, out Color parsed) ? parsed : Color.white;
                _tintByDiceId[dice.Id] = tint;
            }

            return tint;
        }
    }
}
