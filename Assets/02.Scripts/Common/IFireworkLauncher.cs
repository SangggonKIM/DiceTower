using UnityEngine;

namespace Game.Common
{
    // 폭죽 한 발: from에서 apex까지 솟은 뒤 burstCount개 파티클로 터진다(월드 좌표).
    public interface IFireworkLauncher
    {
        void Launch(Vector2 from, Vector2 apex, Color color, int burstCount);

        // 앞 폭죽의 발사음과 겹치지 않게 간격을 두고 차례로 쏜다.
        void LaunchInTurn(Vector2 from, Vector2 apex, Color color, int burstCount);

        // 불씨 없이 그 자리에서 바로 터뜨린다.
        void Explode(Vector2 position, Color color, int burstCount, float maxSpeed);
    }
}
