using System;
using System.Collections.Generic;

namespace Game.UI
{
    // 점수가 한 번 오르는 순간. 주사위 스텝은 점수 합을 쌓고, 보너스 스텝은 족보·배수 하나를 얹는다.
    public sealed class ScoreStep
    {
        private const double NoGrowth = 1;

        private ScoreStep(double runningScore, double growth, IReadOnlyList<int> dieIndices, ScoreBonus bonus)
        {
            RunningScore = runningScore;
            Growth = growth;
            DieIndices = dieIndices;
            Bonus = bonus;
        }

        // 이 스텝까지 계산한 점수.
        public double RunningScore { get; }

        // 이 스텝에서 점수가 몇 배가 됐는지. 주사위 스텝은 1이다.
        public double Growth { get; }

        // 이 스텝에서 점수가 붙는 주사위. 왼쪽에서 오른쪽 순서. 보너스 스텝은 비어 있다.
        public IReadOnlyList<int> DieIndices { get; }

        // 주사위 스텝이면 null.
        public ScoreBonus Bonus { get; }

        public static ScoreStep AddDice(double runningScore, IReadOnlyList<int> dieIndices)
        {
            return new ScoreStep(runningScore, NoGrowth, dieIndices, null);
        }

        public static ScoreStep ApplyBonus(double runningScore, double growth, ScoreBonus bonus)
        {
            return new ScoreStep(runningScore, growth, Array.Empty<int>(), bonus);
        }
    }
}
