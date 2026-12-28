using System;
using UnityEngine;

namespace Game.Common
{
    // 폭죽 한 발: from에서 apex까지 솟은 뒤 터진다(월드 좌표).
    public interface IFireworkLauncher
    {
        event Action<FireworkSize> OnBurst;

        void Launch(Vector2 from, Vector2 apex, Color color, FireworkSize size);

        // 앞 폭죽의 발사음과 겹치지 않게 간격을 두고 차례로 쏜다.
        void LaunchInTurn(Vector2 from, Vector2 apex, Color color, FireworkSize size);

        // 불씨 없이 그 자리에서 바로 터뜨린다.
        void Explode(Vector2 position, Color color, FireworkSize size);
    }
}
