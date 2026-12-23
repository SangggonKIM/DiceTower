using System;
using System.Collections.Generic;

namespace Game.UI
{
    // 점수가 한 번 오르는 순간. 주사위 스텝은 점수 합을, 족보·배수 스텝은 배율을 올린다.
    public sealed class ScoreStep
    {
        private ScoreStep(double scoreSum, double multiplier, IReadOnlyList<int> dieIndices, double addedPoints, IReadOnlyList<BreakdownLine> lines)
        {
            ScoreSum = scoreSum;
            Multiplier = multiplier;
            DieIndices = dieIndices;
            AddedPoints = addedPoints;
            Lines = lines;
        }

        // 이 스텝까지 더한 주사위 점수 합.
        public double ScoreSum { get; }

        // 이 스텝까지 곱한 배율.
        public double Multiplier { get; }

        // 이 스텝에서 튀는 주사위. 족보·배수 스텝은 비어 있다.
        public IReadOnlyList<int> DieIndices { get; }

        public double AddedPoints { get; }

        // 이 스텝에서 함께 펼쳐지는 내역 줄.
        public IReadOnlyList<BreakdownLine> Lines { get; }

        public double RunningScore
        {
            get { return ScoreSum * Multiplier; }
        }

        public static ScoreStep AddDice(double scoreSum, IReadOnlyList<int> dieIndices, double addedPoints, IReadOnlyList<BreakdownLine> lines)
        {
            return new ScoreStep(scoreSum, 1, dieIndices, addedPoints, lines);
        }

        public static ScoreStep RaiseMultiplier(double scoreSum, double multiplier, IReadOnlyList<BreakdownLine> lines)
        {
            return new ScoreStep(scoreSum, multiplier, Array.Empty<int>(), 0, lines);
        }
    }
}
