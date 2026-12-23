using UnityEngine;

namespace Game.Common
{
    // 큰 달성(도감 완성, 기록 목표 돌파)을 배너와 폭죽 몇 발로 축하한다.
    public interface ICelebration
    {
        void Celebrate(string bannerText, Color bannerColor);
    }
}
