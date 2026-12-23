using System;
using System.Collections.Generic;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 계산이 끝난 굴림 결과를 주사위 → 족보 → 배수 순서의 스텝으로 나눈다. 점수를 다시 계산하지 않는다.
    // 값이 오르지 않는 내역 줄(x1 배율 등)은 소리 낼 것이 없어서 바로 앞 스텝에 붙인다.
    public sealed class ScoreStepBuilder
    {
        private const double NoMultiplier = 1;
        private const int MinDiceStepCount = 3;
        // 클수록 앞쪽은 한 개씩, 뒤쪽은 크게 묶인다.
        private const float DiceGroupingPower = 3f;

        private readonly ComboTable _comboTable;
        private readonly Color _lineColor;
        private readonly Color _itemLineColor;

        private List<BreakdownLine> _currentLines;
        private List<ScoreStep> _multiplierSteps;
        private double _scoreSum;
        private double _multiplier;

        public ScoreStepBuilder(ComboTable comboTable, Color lineColor, Color itemLineColor)
        {
            _comboTable = comboTable;
            _lineColor = lineColor;
            _itemLineColor = itemLineColor;
        }

        // dieOrder: 점수를 더할 주사위 순서. maxStepCount를 넘으면 뒤쪽 주사위를 묶는다.
        public List<ScoreStep> BuildSteps(RollResult result, IReadOnlyList<int> dieOrder, int maxStepCount)
        {
            var sumLines = new List<BreakdownLine>();
            _currentLines = sumLines;
            _multiplierSteps = new List<ScoreStep>();
            _scoreSum = result.DiceScoreSum;
            _multiplier = NoMultiplier;

            AttachLine("SUM " + NumberFormatter.Format(result.DiceScoreSum));
            AddComboSteps(result);
            AddMultiplier("GOLD", result.GoldMultiplier);
            AddMultiplier("MILESTONE", result.MilestoneMultiplier);
            if (result.Shake.IsCharged)
            {
                AddMultiplier("SHAKE", result.Shake.GoldMultiplier);
            }

            AddItemSteps(result);
            AttachDiceGrantLines(result.DiceGrant);

            int diceStepCount = Math.Max(MinDiceStepCount, maxStepCount - _multiplierSteps.Count);
            List<ScoreStep> steps = BuildDiceSteps(result, dieOrder, diceStepCount, sumLines);
            steps.AddRange(_multiplierSteps);
            return steps;
        }

        private static List<ScoreStep> BuildDiceSteps(RollResult result, IReadOnlyList<int> dieOrder, int maxDiceStepCount, IReadOnlyList<BreakdownLine> sumLines)
        {
            int stepCount = Math.Min(maxDiceStepCount, dieOrder.Count);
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
                steps.Add(ScoreStep.AddDice(scoreSum, dieIndices, addedPoints, isLastDiceStep ? sumLines : Array.Empty<BreakdownLine>()));
            }

            return steps;
        }

        private static int CalculateDiceGroupEnd(int groupNumber, int groupCount, int diceCount, int groupStart)
        {
            float progress = (float)groupNumber / groupCount;
            int curvedEnd = Mathf.RoundToInt(diceCount * Mathf.Pow(progress, DiceGroupingPower));
            return Math.Max(groupStart + 1, curvedEnd);
        }

        // 족보마다 오르는 배율에 COMBO+ 강화분을 나눠 담아, 마지막 족보에서 정확히 ComboMultiplier가 되게 한다.
        private void AddComboSteps(RollResult result)
        {
            double totalBonus = 0;
            foreach (ComboHit combo in result.Combos)
            {
                totalBonus += combo.Bonus;
            }

            double shownBonus = 0;
            foreach (ComboHit combo in result.Combos)
            {
                shownBonus += combo.Bonus;
                double comboMultiplier = NoMultiplier + ((result.ComboMultiplier - NoMultiplier) * shownBonus / totalBonus);
                AddStep(comboMultiplier, CreateComboLine(combo));
            }

            AttachLine("COMBO x" + NumberFormatter.FormatMultiplier(result.ComboMultiplier));
        }

        private BreakdownLine CreateComboLine(ComboHit combo)
        {
            string hitCountSuffix = combo.HitCount > 1 ? " x" + combo.HitCount : string.Empty;
            ComboTier tier = _comboTable.FindTier(combo.Bonus);
            string text = combo.Combo.Name + hitCountSuffix + " +" + NumberFormatter.FormatMultiplier(combo.Bonus);
            return new BreakdownLine(text, ParseColor(tier.Color), tier);
        }

        private void AddItemSteps(RollResult result)
        {
            foreach (ItemTrigger trigger in result.ItemTriggers)
            {
                if (trigger.IsRollMultiplier)
                {
                    string text = trigger.Item.Name + " x" + NumberFormatter.FormatMultiplier(trigger.RollMultiplier);
                    AddStep(_multiplier * trigger.RollMultiplier, new BreakdownLine(text, _itemLineColor, null));
                }
            }
        }

        private void AttachDiceGrantLines(DiceGrant diceGrant)
        {
            if (diceGrant.AddedDiceIds.Count > 0)
            {
                AttachLine("GENESIS +" + diceGrant.AddedDiceIds.Count + " DICE");
            }

            if (diceGrant.Promotions.Count > 0)
            {
                AttachLine("RANK UP " + diceGrant.Promotions.Count);
            }
        }

        private void AddMultiplier(string label, double multiplier)
        {
            string text = label + " x" + NumberFormatter.FormatMultiplier(multiplier);
            if (multiplier <= NoMultiplier)
            {
                AttachLine(text);
                return;
            }

            AddStep(_multiplier * multiplier, new BreakdownLine(text, _lineColor, null));
        }

        private void AddStep(double multiplier, BreakdownLine line)
        {
            _multiplier = multiplier;
            _currentLines = new List<BreakdownLine> { line };
            _multiplierSteps.Add(ScoreStep.RaiseMultiplier(_scoreSum, multiplier, _currentLines));
        }

        private void AttachLine(string text)
        {
            _currentLines.Add(new BreakdownLine(text, _lineColor, null));
        }

        private static Color ParseColor(string htmlColor)
        {
            return ColorUtility.TryParseHtmlString(htmlColor, out Color color) ? color : Color.white;
        }
    }
}
