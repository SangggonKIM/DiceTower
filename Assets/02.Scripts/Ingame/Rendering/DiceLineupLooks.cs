using System.Collections.Generic;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 통 안 주사위의 겉모습. 승급 연출을 기다리는 주사위는 승급 전 모습을 유지한다.
    public sealed class DiceLineupLooks
    {
        private readonly Dictionary<string, DieLook> _lookByDiceId = new Dictionary<string, DieLook>();
        private readonly Dictionary<int, DieLook> _heldLookByDie = new Dictionary<int, DieLook>();
        private List<DieLook> _currentLooks = new List<DieLook>();
        private List<DieLook> _previousLooks = new List<DieLook>();

        public void Apply(IReadOnlyList<DiceRow> lineup)
        {
            (_currentLooks, _previousLooks) = (_previousLooks, _currentLooks);
            _currentLooks.Clear();
            foreach (DiceRow dice in lineup)
            {
                _currentLooks.Add(FindLook(dice));
            }

            if (_currentLooks.Count < _previousLooks.Count)
            {
                _heldLookByDie.Clear();
            }
        }

        public DieLook LookOf(int dieIndex)
        {
            return _heldLookByDie.TryGetValue(dieIndex, out DieLook heldLook) ? heldLook : _currentLooks[dieIndex];
        }

        public void HoldPrevious(int dieIndex)
        {
            if (dieIndex < _previousLooks.Count && !_heldLookByDie.ContainsKey(dieIndex))
            {
                _heldLookByDie[dieIndex] = _previousLooks[dieIndex];
            }
        }

        public void Release(int dieIndex)
        {
            _heldLookByDie.Remove(dieIndex);
        }

        private DieLook FindLook(DiceRow dice)
        {
            if (!_lookByDiceId.TryGetValue(dice.Id, out DieLook look))
            {
                look = CreateLook(dice);
                _lookByDiceId[dice.Id] = look;
            }

            return look;
        }

        private static DieLook CreateLook(DiceRow dice)
        {
            if (dice.IsPrismatic)
            {
                return new DieLook(Color.white, true);
            }

            return ColorUtility.TryParseHtmlString(dice.Color, out Color tint) ? new DieLook(tint, false) : DieLook.Plain;
        }
    }
}
