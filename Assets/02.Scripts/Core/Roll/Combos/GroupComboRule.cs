using Game.Data;

namespace Game.Core
{
    // 같은 눈이 정확히 Size개인 그룹마다 Bonus
    public sealed class GroupComboRule : IComboRule
    {
        private readonly ComboRow _combo;

        public GroupComboRule(ComboRow combo)
        {
            _combo = combo;
        }

        public ComboHit Evaluate(DiceFaceCounts faceCounts)
        {
            int groupCount = 0;
            for (int face = DiceFaceCounts.MinFace; face <= DiceFaceCounts.MaxFace; face++)
            {
                if (faceCounts.CountOf(face) == _combo.Size)
                {
                    groupCount++;
                }
            }

            return new ComboHit(_combo, groupCount, groupCount * _combo.Bonus);
        }
    }
}
