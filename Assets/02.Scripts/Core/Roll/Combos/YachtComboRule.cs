using Game.Data;

namespace Game.Core
{
    // 같은 눈이 Size개 이상인 그룹마다 Bonus + 초과 1개당 ExtraBonusPerDie
    public sealed class YachtComboRule : IComboRule
    {
        private readonly ComboRow _combo;

        public YachtComboRule(ComboRow combo)
        {
            _combo = combo;
        }

        public ComboHit Evaluate(DiceFaceCounts faceCounts)
        {
            int groupCount = 0;
            double bonus = 0;
            for (int face = DiceFaceCounts.MinFace; face <= DiceFaceCounts.MaxFace; face++)
            {
                int count = faceCounts.CountOf(face);
                if (count >= _combo.Size)
                {
                    groupCount++;
                    bonus += _combo.Bonus + (count - _combo.Size) * _combo.ExtraBonusPerDie;
                }
            }

            return new ComboHit(_combo, groupCount, bonus);
        }
    }
}
