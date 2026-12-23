using UnityEngine;

namespace Game.UI
{
    // 도트 한 칸이 기준 해상도 3px이라, 칸 사이에 멈추면 배경과 격자가 어긋나 보인다.
    public static class PixelGrid
    {
        public const float CellSize = 3f;

        public static Vector2 Snap(Vector2 position)
        {
            return new Vector2(Mathf.Round(position.x / CellSize) * CellSize, Mathf.Round(position.y / CellSize) * CellSize);
        }
    }
}
