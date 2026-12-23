using System;
using Game.Data;

namespace Game.Core
{
    public static class EconomyCalculator
    {
        // 보유 Interval개마다 곱해지고, k번째 배율 = FirstMult + MultStep × (k - 1) + bonusPerMilestone(GOLD RESERVE). 25개 x2, 50개 x5(=2×2.5) …
        public static double CalculateMilestoneMultiplier(int totalDiceCount, MilestoneSettings milestone, double bonusPerMilestone = 0)
        {
            int reachedMilestones = totalDiceCount / milestone.Interval;
            double multiplier = 1;
            for (int milestoneIndex = 0; milestoneIndex < reachedMilestones; milestoneIndex++)
            {
                multiplier *= milestone.FirstMult + milestone.MultStep * milestoneIndex + bonusPerMilestone;
            }

            return multiplier;
        }

        public static int CalculateNextMilestoneDiceCount(int totalDiceCount, MilestoneSettings milestone)
        {
            return ((totalDiceCount / milestone.Interval) + 1) * milestone.Interval;
        }

        // 기획서 8절 표(보유 1개 → 22, 10개 → 365)가 소수점 아래를 버린 값이라 버림으로 맞춘다.
        public static double CalculateDicePrice(int ownedDiceCount, DicePriceSettings price, double priceMultiplier = 1)
        {
            double exponent = price.ExponentScale * Math.Pow(ownedDiceCount, price.CountPower);
            return Math.Floor(price.Base * Math.Pow(10, exponent) * priceMultiplier);
        }

        public static double CalculateDiceBatchPrice(int ownedDiceCount, int quantity, DicePriceSettings price, double priceMultiplier = 1)
        {
            double totalPrice = 0;
            for (int offset = 0; offset < quantity; offset++)
            {
                totalPrice += CalculateDicePrice(ownedDiceCount + offset, price, priceMultiplier);
            }

            return totalPrice;
        }

        public static int CalculateAffordableDiceCount(int ownedDiceCount, double gold, int maxQuantity, DicePriceSettings price, double priceMultiplier = 1)
        {
            double totalPrice = 0;
            int quantity = 0;
            while (quantity < maxQuantity)
            {
                double nextPrice = CalculateDicePrice(ownedDiceCount + quantity, price, priceMultiplier);
                if (totalPrice + nextPrice > gold)
                {
                    break;
                }

                totalPrice += nextPrice;
                quantity++;
            }

            return quantity;
        }
    }
}
