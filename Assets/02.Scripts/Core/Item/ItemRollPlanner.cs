using System;
using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 굴림 하나에서 아이템의 운(확률·무작위 선택)을 정하고 눈과 주사위 배율에 반영한다(기획서 19-3절).
    public sealed class ItemRollPlanner
    {
        private const int MinPickedDice = 1;

        private readonly IRandomSource _randomSource;

        public ItemRollPlanner(IRandomSource randomSource)
        {
            _randomSource = randomSource;
        }

        // rollNumber = 이번 굴림이 몇 번째 굴림인지(1부터).
        public ItemRollBonus PlanRollAtToss(ItemModifiers items, int rollNumber, bool isAutoRoll)
        {
            var bonus = new ItemRollBonus(items);
            if (items.RouletteFaceGold != null)
            {
                bonus.RouletteFace = DiceFaceCounts.MinFace + PickIndex(DiceFaceCounts.MaxFace);
            }

            ItemRow everyNth = items.EveryNthRollGold;
            if (everyNth != null && everyNth.Count > 0 && rollNumber % everyNth.Count == 0)
            {
                bonus.AddRollMultiplier(everyNth, everyNth.Value);
            }

            ItemRow chanceRoll = items.ChanceRollGold;
            if (chanceRoll != null && _randomSource.NextDouble() < chanceRoll.Ratio)
            {
                bonus.AddRollMultiplier(chanceRoll, chanceRoll.Value);
            }

            if (isAutoRoll && items.AutoRollBoost != null)
            {
                bonus.AddRollMultiplier(items.AutoRollBoost, items.AutoRollBoost.Value);
            }

            return bonus;
        }

        public RolledDie FlipFace(RolledDie rolledDie, ItemModifiers items)
        {
            ItemRow faceFlip = items.FaceFlip;
            if (faceFlip == null || rolledDie.Face != faceFlip.Count)
            {
                return rolledDie;
            }

            return rolledDie.ChangeFaceByItem((int)faceFlip.Value, DieItemMarks.FaceFlipped);
        }

        public void ApplyToRolledDice(List<RolledDie> rolledDice, ItemModifiers items)
        {
            if (rolledDice.Count == 0)
            {
                return;
            }

            if (items.WildFace != null)
            {
                ChangeToMostCommonFace(rolledDice, items.WildFace.Ratio);
            }

            ItemRow randomDiceGold = items.RandomDiceGold;
            if (randomDiceGold != null)
            {
                foreach (int dieIndex in PickDiceIndices(rolledDice.Count, randomDiceGold.Ratio))
                {
                    rolledDice[dieIndex] = rolledDice[dieIndex].MultiplyGoldByItem(randomDiceGold.Value, DieItemMarks.Diamond);
                }
            }
        }

        public void PlanRollAtCompletion(ItemRollBonus bonus, ItemModifiers items)
        {
            ItemRow doubleUp = items.DoubleUp;
            if (doubleUp == null)
            {
                return;
            }

            double multiplier = 1;
            for (int attempt = 0; attempt < doubleUp.Count && _randomSource.NextDouble() < doubleUp.Ratio; attempt++)
            {
                multiplier *= doubleUp.Value;
            }

            if (multiplier > 1)
            {
                bonus.AddRollMultiplier(doubleUp, multiplier);
            }
        }

        private void ChangeToMostCommonFace(List<RolledDie> rolledDice, double ratio)
        {
            int mostCommonFace = FindMostCommonFace(rolledDice);
            foreach (int dieIndex in PickDiceIndices(rolledDice.Count, ratio))
            {
                if (rolledDice[dieIndex].Face != mostCommonFace)
                {
                    rolledDice[dieIndex] = rolledDice[dieIndex].ChangeFaceByItem(mostCommonFace, DieItemMarks.Wild);
                }
            }
        }

        private static int FindMostCommonFace(List<RolledDie> rolledDice)
        {
            var faces = new List<int>(rolledDice.Count);
            foreach (RolledDie rolledDie in rolledDice)
            {
                faces.Add(rolledDie.Face);
            }

            var counts = new DiceFaceCounts(faces);
            int mostCommonFace = DiceFaceCounts.MaxFace;
            for (int face = DiceFaceCounts.MaxFace; face >= DiceFaceCounts.MinFace; face--)
            {
                if (counts.CountOf(face) > counts.CountOf(mostCommonFace))
                {
                    mostCommonFace = face;
                }
            }

            return mostCommonFace;
        }

        // 전체 중 ratio 비율(반올림, 최소 1개)을 겹치지 않게 고른다. 앞에서부터 섞는 부분 Fisher-Yates.
        private List<int> PickDiceIndices(int diceCount, double ratio)
        {
            int pickCount = Math.Min(diceCount, Math.Max(MinPickedDice, (int)Math.Round(diceCount * ratio)));
            var indices = new List<int>(diceCount);
            for (int dieIndex = 0; dieIndex < diceCount; dieIndex++)
            {
                indices.Add(dieIndex);
            }

            for (int slot = 0; slot < pickCount; slot++)
            {
                int swapIndex = slot + PickIndex(diceCount - slot);
                (indices[slot], indices[swapIndex]) = (indices[swapIndex], indices[slot]);
            }

            return indices.GetRange(0, pickCount);
        }

        private int PickIndex(int count)
        {
            return Math.Min(count - 1, (int)(_randomSource.NextDouble() * count));
        }
    }
}
