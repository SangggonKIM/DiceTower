using UnityEngine;

namespace Game.Common
{
    // 기획서 15절 게임필 도구. 같은 순간에 여러 번 불리면 합치지 않고 가장 큰 값을 쓴다.
    public interface IGameFeel
    {
        // strength: 월드 유닛 흔들림 폭
        void AddScreenShake(float strength);

        // 정해진 시간(실제 시간)이 지나면 완전히 멈추는 흔들림.
        void ShakeScreenFor(float strength, float seconds);

        void Hitstop(float seconds);

        void FlashScreen(Color color, float alpha);

        // 서서히 사라지지 않고 정해진 프레임 수만큼만 번쩍인다.
        void BlinkScreen(Color color, float alpha, int frameCount);
    }
}
