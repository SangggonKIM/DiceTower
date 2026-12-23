using System;

namespace Game.Core
{
    // 아이템이 이 주사위에 무엇을 했는지. 점수는 RolledDie의 눈과 배율로 계산하고, 이 표시는 연출에만 쓴다.
    [Flags]
    public enum DieItemMarks
    {
        None = 0,
        FaceFlipped = 1,
        Wild = 2,
        Diamond = 4,
    }
}
