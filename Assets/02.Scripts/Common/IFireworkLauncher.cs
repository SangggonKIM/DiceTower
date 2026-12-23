using UnityEngine;

namespace Game.Common
{
    // 폭죽 한 발: from에서 apex까지 솟은 뒤 burstCount개 파티클로 터진다(월드 좌표).
    public interface IFireworkLauncher
    {
        void Launch(Vector2 from, Vector2 apex, Color color, int burstCount);
    }
}
