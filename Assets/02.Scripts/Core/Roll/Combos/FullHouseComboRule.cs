using Game.Data;

namespace Game.Core
{
    // 기획서 6절: 같은 눈 3개 이상 그룹 + 다른 눈 2개 이상 그룹. 테이블 Size는 쓰지 않는다.
    public sealed class FullHouseComboRule : IComboRule
    {
        private const int MainGroupMinSize = 3;
        private const int SideGroupMinSize = 2;
        private const int HitOnce = 1;

        private readonly ComboRow _combo;

        public FullHouseComboRule(ComboRow combo)
        {
            _combo = combo;
        }

        public ComboHit Evaluate(DiceFaceCounts faceCounts)
        {
            for (int mainFace = DiceFaceCounts.MinFace; mainFace <= DiceFaceCounts.MaxFace; mainFace++)
            {
                if (faceCounts.CountOf(mainFace) >= MainGroupMinSize && HasSideGroup(faceCounts, mainFace))
                {
                    return new ComboHit(_combo, HitOnce, _combo.Bonus);
                }
            }

            return ComboHit.Miss(_combo);
        }

        private static bool HasSideGroup(DiceFaceCounts faceCounts, int mainFace)
        {
            for (int face = DiceFaceCounts.MinFace; face <= DiceFaceCounts.MaxFace; face++)
            {
                if (face != mainFace && faceCounts.CountOf(face) >= SideGroupMinSize)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
