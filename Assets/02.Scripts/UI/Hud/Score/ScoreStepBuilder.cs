using System.Collections.Generic;
using Game.Core;

namespace Game.UI
{
    // 계산이 끝난 굴림 결과를 점수가 오르는 순서의 스텝으로 나눈다. 점수를 다시 계산하지 않는다.
    public static class ScoreStepBuilder
    {
        private const double BaseMultiplier = 1;

        // dieGroups: 점수가 한 번 오를 때 함께 더하는 주사위들. 더하는 순서대로 들어 있다.
        public static List<ScoreStep> BuildDiceSteps(RollResult result, IReadOnlyList<List<int>> dieGroups)
        {
            var steps = new List<ScoreStep>(dieGroups.Count);
            double scoreSum = 0;
            for (int stepIndex = 0; stepIndex < dieGroups.Count; stepIndex++)
            {
                foreach (int dieIndex in dieGroups[stepIndex])
                {
                    scoreSum += result.DieScores[dieIndex];
                }

                bool isLastDiceStep = stepIndex == dieGroups.Count - 1;
                steps.Add(ScoreStep.AddDice(isLastDiceStep ? result.DiceScoreSum : scoreSum, dieGroups[stepIndex]));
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
    }
}
