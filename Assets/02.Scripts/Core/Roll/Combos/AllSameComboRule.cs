using Game.Data;

namespace Game.Core
{
    // 주사위가 Size개 이상이고 전부 같은 눈
    public sealed class AllSameComboRule : IComboRule
    {
        private const int HitOnce = 1;

        private readonly ComboRow _combo;

        public AllSameComboRule(ComboRow combo)
        {
            _combo = combo;
        }

        public ComboHit Evaluate(DiceFaceCounts faceCounts)
        {
            if (faceCounts.TotalDice < _combo.Size)
            {
                return ComboHit.Miss(_combo);
            }

            for (int face = DiceFaceCounts.MinFace; face <= DiceFaceCounts.MaxFace; face++)
            {
                if (faceCounts.CountOf(face) == faceCounts.TotalDice)
                {
                    return new ComboHit(_combo, HitOnce, _combo.Bonus);
                }
            }

            return ComboHit.Miss(_combo);
        }
    }
}
