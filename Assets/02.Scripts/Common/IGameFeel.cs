using UnityEngine;

namespace Game.Common
{
    // 기획서 15절 게임필 도구. 같은 순간에 여러 번 불리면 합치지 않고 가장 큰 값을 쓴다.
    public interface IGameFeel
    {
        // strength: 월드 유닛 흔들림 폭
        void AddScreenShake(float strength);

        void Hitstop(float seconds);

        void FlashScreen(Color color, float alpha);
    }
}
