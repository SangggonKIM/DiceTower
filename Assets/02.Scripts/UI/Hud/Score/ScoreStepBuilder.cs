using System;
using System.Collections.Generic;
using Game.Core;
using UnityEngine;

namespace Game.UI
{
    // 계산이 끝난 굴림 결과를 점수가 오르는 순서의 스텝으로 나눈다. 점수를 다시 계산하지 않는다.
    public static class ScoreStepBuilder
    {
        private const double BaseMultiplier = 1;
        // 클수록 앞쪽은 한 개씩, 뒤쪽은 크게 묶인다.
        private const float DiceGroupingPower = 3f;

        // dieOrder: 점수를 더할 주사위 순서. maxStepCount를 넘으면 뒤쪽 주사위를 묶는다.
        public static List<ScoreStep> BuildDiceSteps(RollResult result, IReadOnlyList<int> dieOrder, int maxStepCount)
        {
            int stepCount = Math.Min(maxStepCount, dieOrder.Count);
            var steps = new List<ScoreStep>(stepCount);
            double scoreSum = 0;
            int nextDie = 0;
            for (int stepIndex = 0; stepIndex < stepCount; stepIndex++)
            {
                int groupEnd = CalculateDiceGroupEnd(stepIndex + 1, stepCount, dieOrder.Count, nextDie);
                var dieIndices = new List<int>(groupEnd - nextDie);
                double addedPoints = 0;
                for (; nextDie < groupEnd; nextDie++)
                {
                    int dieIndex = dieOrder[nextDie];
                    dieIndices.Add(dieIndex);
                    addedPoints += result.DieScores[dieIndex];
                }

                bool isLastDiceStep = stepIndex == stepCount - 1;
                scoreSum = isLastDiceStep ? result.DiceScoreSum : scoreSum + addedPoints;
                steps.Add(ScoreStep.AddDice(scoreSum, dieIndices, addedPoints));
            }

            return steps;
        }

        // 족보끼리는 더하고 배수끼리는 곱하므로, 어떤 순서로 얹어도 마지막 점수는 같다.
        public static List<ScoreStep> BuildBonusSteps(double diceScoreSum, IReadOnlyList<ScoreBonus> bonuses)
        {
            var steps = new List<ScoreStep>(bonuses.Count);
            double comboMultiplier = BaseMultiplier;
            double multiplier = BaseMultiplier;
            double totalMultiplier = BaseMultiplier;
            foreach (ScoreBonus bonus in bonuses)
            {
                comboMultiplier += bonus.AddedComboMultiplier;
                multiplier *= bonus.Multiplier;
                double raisedMultiplier = comboMultiplier * multiplier;
                steps.Add(ScoreStep.ApplyBonus(diceScoreSum * raisedMultiplier, raisedMultiplier / totalMultiplier, bonus));
                totalMultiplier = raisedMultiplier;
            }

            return steps;
        }

        private static int CalculateDiceGroupEnd(int groupNumber, int groupCount, int diceCount, int groupStart)
        {
            float progress = (float)groupNumber / groupCount;
            int curvedEnd = Mathf.RoundToInt(diceCount * Mathf.Pow(progress, DiceGroupingPower));
            return Math.Max(groupStart + 1, curvedEnd);
        }
    }
}
