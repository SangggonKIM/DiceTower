using Game.Data;

namespace Game.Core
{
    public static class EconomyCalculator
    {
        // 보유 Interval개마다 곱해지고, k번째 배율 = FirstMult + MultStep × (k - 1). 25개 x2, 50개 x5(=2×2.5) …
        public static double CalculateMilestoneMultiplier(int totalDiceCount, MilestoneSettings milestone)
        {
            int reachedMilestones = totalDiceCount / milestone.Interval;
            double multiplier = 1;
            for (int milestoneIndex = 0; milestoneIndex < reachedMilestones; milestoneIndex++)
            {
                multiplier *= milestone.FirstMult + milestone.MultStep * milestoneIndex;
            }

            return multiplier;
        }
    }
}
