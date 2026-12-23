using System.Collections.Generic;
using Game.Data;

namespace Game.Ingame
{
    // 통 안 주사위 순서. 바디 번호가 바뀌지 않도록 보유 수가 바뀌면 기존 자리는 그대로 두고,
    // 줄어든 종류의 자리는 늘어난 종류로 바꾸고(승급) 남은 것은 뒤에 붙인다(입장).
    public sealed class DiceLineup
    {
        private readonly List<DiceRow> _dice = new List<DiceRow>();
        private readonly List<int> _rankedUpIndices = new List<int>();

        public IReadOnlyList<DiceRow> Dice
        {
            get { return _dice; }
        }

        public IReadOnlyList<int> RankedUpIndices
        {
            get { return _rankedUpIndices; }
        }

        public void Apply(IReadOnlyList<DiceRow> ownedDice)
        {
            _rankedUpIndices.Clear();
            if (ownedDice.Count < _dice.Count)
            {
                _dice.Clear();
                _dice.AddRange(ownedDice);
                return;
            }

            Dictionary<DiceRow, int> missingCounts = CountMissingDice(ownedDice);
            Queue<int> freedIndices = FreeSurplusIndices(missingCounts);
            foreach (KeyValuePair<DiceRow, int> missing in missingCounts)
            {
                for (int copy = 0; copy < missing.Value; copy++)
                {
                    PlaceDie(missing.Key, freedIndices);
                }
            }
        }

        private Dictionary<DiceRow, int> CountMissingDice(IReadOnlyList<DiceRow> ownedDice)
        {
            var missingCounts = new Dictionary<DiceRow, int>();
            foreach (DiceRow dice in ownedDice)
            {
                missingCounts.TryGetValue(dice, out int count);
                missingCounts[dice] = count + 1;
            }

            foreach (DiceRow dice in _dice)
            {
                missingCounts.TryGetValue(dice, out int count);
                missingCounts[dice] = count - 1;
            }

            return missingCounts;
        }

        private Queue<int> FreeSurplusIndices(Dictionary<DiceRow, int> missingCounts)
        {
            var freedIndices = new Queue<int>();
            for (int dieIndex = _dice.Count - 1; dieIndex >= 0; dieIndex--)
            {
                DiceRow dice = _dice[dieIndex];
                if (missingCounts[dice] < 0)
                {
                    missingCounts[dice]++;
                    freedIndices.Enqueue(dieIndex);
                }
            }

            return freedIndices;
        }

        private void PlaceDie(DiceRow dice, Queue<int> freedIndices)
        {
            if (freedIndices.Count > 0)
            {
                int dieIndex = freedIndices.Dequeue();
                _dice[dieIndex] = dice;
                _rankedUpIndices.Add(dieIndex);
                return;
            }

            _dice.Add(dice);
        }
    }
}
