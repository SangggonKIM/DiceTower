using System.Collections.Generic;

namespace Game.Core
{
    // 정착 효과가 이번 굴림의 다른 주사위 눈을 바꿀 때 쓰는 창구. 실제로 오른 주사위만 Raises에 남긴다.
    public sealed class DiceSettleContext
    {
        private readonly List<RolledDie> _rolledDice;
        private readonly List<DieFaceRaise> _raises = new List<DieFaceRaise>();

        public DiceSettleContext(int sourceIndex, IReadOnlyList<int> targetIndices, List<RolledDie> rolledDice)
        {
            SourceIndex = sourceIndex;
            TargetIndices = targetIndices;
            _rolledDice = rolledDice;
        }

        public int SourceIndex { get; }

        public RolledDie SourceDie
        {
            get { return _rolledDice[SourceIndex]; }
        }

        public IReadOnlyList<int> TargetIndices { get; }

        public IReadOnlyList<DieFaceRaise> Raises
        {
            get { return _raises; }
        }

        public void RaiseFace(int targetIndex, int amount)
        {
            RolledDie before = _rolledDice[targetIndex];
            RolledDie after = before.RaiseFace(amount);
            if (after.Face == before.Face)
            {
                return;
            }

            _rolledDice[targetIndex] = after;
            _raises.Add(new DieFaceRaise(targetIndex, after.Face - before.Face));
        }
    }
}
