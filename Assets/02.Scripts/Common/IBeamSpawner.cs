using UnityEngine;

namespace Game.Common
{
    // 아래에서 위로 솟았다 사라지는 빛기둥(월드 좌표).
    public interface IBeamSpawner
    {
        void ShowBeam(Vector2 bottomPosition, float width, float height, Color color);
    }
}
