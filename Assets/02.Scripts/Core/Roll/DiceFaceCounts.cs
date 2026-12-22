using System.Collections.Generic;

namespace Game.Core
{
    // 주사위가 수백 개라 족보는 눈 하나하나가 아니라 "눈 값별 개수"로 판정한다.
    public sealed class DiceFaceCounts
    {
        public const int MinFace = 1;
        public const int MaxFace = 6;

        private readonly int[] _countByFace = new int[MaxFace + 1];

        public DiceFaceCounts(IEnumerable<int> faces)
        {
            foreach (int face in faces)
            {
                _countByFace[face]++;
                TotalDice++;
            }
        }

        public int TotalDice { get; }

        public int CountOf(int face)
        {
            return _countByFace[face];
        }
    }
}
