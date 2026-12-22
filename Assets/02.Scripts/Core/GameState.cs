using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    public sealed class GameState
    {
        private readonly Dictionary<string, int> _diceCountsById;
        private readonly Dictionary<string, int> _upgradeLevelsById;
        private readonly List<string> _augmentIds;

        private GameState(
            double gold,
            double totalEarnedGold,
            double bestRollGold,
            int rollCount,
            double playTimeSeconds,
            bool isCleared,
            Dictionary<string, int> diceCountsById,
            Dictionary<string, int> upgradeLevelsById,
            List<string> augmentIds)
        {
            Gold = gold;
            TotalEarnedGold = totalEarnedGold;
            BestRollGold = bestRollGold;
            RollCount = rollCount;
            PlayTimeSeconds = playTimeSeconds;
            IsCleared = isCleared;
            _diceCountsById = diceCountsById;
            _upgradeLevelsById = upgradeLevelsById;
            _augmentIds = augmentIds;
        }

        public double Gold { get; }

        public double TotalEarnedGold { get; }

        public double BestRollGold { get; }

        public int RollCount { get; }

        public double PlayTimeSeconds { get; }

        public bool IsCleared { get; }

        public IReadOnlyList<string> AugmentIds
        {
            get { return _augmentIds; }
        }

        public int TotalDiceCount
        {
            get
            {
                int total = 0;
                foreach (int count in _diceCountsById.Values)
                {
                    total += count;
                }

                return total;
            }
        }

        public static GameState CreateNew(BalanceTable balance)
        {
            var diceCountsById = new Dictionary<string, int> { { balance.StartDiceId, balance.StartDiceCount } };
            return new GameState(
                balance.StartGold,
                totalEarnedGold: 0,
                bestRollGold: 0,
                rollCount: 0,
                playTimeSeconds: 0,
                isCleared: false,
                diceCountsById,
                new Dictionary<string, int>(),
                new List<string>());
        }

        public static GameState FromSaveData(SaveData saveData)
        {
            var diceCountsById = new Dictionary<string, int>();
            foreach (DiceCountEntry entry in saveData.DiceCounts ?? new DiceCountEntry[0])
            {
                diceCountsById[entry.DiceId] = entry.Count;
            }

            var upgradeLevelsById = new Dictionary<string, int>();
            foreach (UpgradeLevelEntry entry in saveData.UpgradeLevels ?? new UpgradeLevelEntry[0])
            {
                upgradeLevelsById[entry.UpgradeId] = entry.Level;
            }

            return new GameState(
                saveData.Gold,
                saveData.TotalEarnedGold,
                saveData.BestRollGold,
                saveData.RollCount,
                saveData.PlayTimeSeconds,
                saveData.IsCleared,
                diceCountsById,
                upgradeLevelsById,
                new List<string>(saveData.AugmentIds ?? new string[0]));
        }

        public int GetDiceCount(string diceId)
        {
            return _diceCountsById.TryGetValue(diceId, out int count) ? count : 0;
        }

        public int GetUpgradeLevel(string upgradeId)
        {
            return _upgradeLevelsById.TryGetValue(upgradeId, out int level) ? level : 0;
        }

        public SaveData ToSaveData()
        {
            var diceCounts = new List<DiceCountEntry>(_diceCountsById.Count);
            foreach (KeyValuePair<string, int> pair in _diceCountsById)
            {
                diceCounts.Add(new DiceCountEntry { DiceId = pair.Key, Count = pair.Value });
            }

            var upgradeLevels = new List<UpgradeLevelEntry>(_upgradeLevelsById.Count);
            foreach (KeyValuePair<string, int> pair in _upgradeLevelsById)
            {
                upgradeLevels.Add(new UpgradeLevelEntry { UpgradeId = pair.Key, Level = pair.Value });
            }

            return new SaveData
            {
                Version = SaveData.CurrentVersion,
                Gold = Gold,
                TotalEarnedGold = TotalEarnedGold,
                BestRollGold = BestRollGold,
                RollCount = RollCount,
                PlayTimeSeconds = PlayTimeSeconds,
                IsCleared = IsCleared,
                DiceCounts = diceCounts.ToArray(),
                UpgradeLevels = upgradeLevels.ToArray(),
                AugmentIds = _augmentIds.ToArray(),
            };
        }
    }
}
