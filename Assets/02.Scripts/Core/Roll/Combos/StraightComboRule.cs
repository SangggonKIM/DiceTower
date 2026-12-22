using Game.Data;

namespace Game.Core
{
    // 연속된 눈 Size개. 여러 스트레이트 중 하나만 인정할지는 ComboEvaluator가 정한다.
    public sealed class StraightComboRule : IComboRule
    {
        private const int HitOnce = 1;

        private readonly ComboRow _combo;

        public StraightComboRule(ComboRow combo)
        {
            _combo = combo;
        }

        public ComboHit Evaluate(DiceFaceCounts faceCounts)
        {
            return FindLongestRun(faceCounts) >= _combo.Size
                ? new ComboHit(_combo, HitOnce, _combo.Bonus)
                : ComboHit.Miss(_combo);
        }

        private static int FindLongestRun(DiceFaceCounts faceCounts)
        {
            int longestRun = 0;
            int currentRun = 0;
            for (int face = DiceFaceCounts.MinFace; face <= DiceFaceCounts.MaxFace; face++)
            {
                currentRun = faceCounts.CountOf(face) > 0 ? currentRun + 1 : 0;
                if (currentRun > longestRun)
                {
                    longestRun = currentRun;
                }
            }

            return longestRun;
        }
    }
}
