using UnityEngine;

namespace Game.UI
{
    // 한 자세를 화면 픽셀 크기로 구운 커서 그림. 가리키는 지점은 왼쪽 아래에서 잰다.
    public sealed class CursorPicture
    {
        public CursorPicture(int id, Vector2Int size, Vector2Int tip)
        {
            Id = id;
            Size = size;
            Tip = tip;
        }

        public int Id { get; }

        public Vector2Int Size { get; }

        public Vector2Int Tip { get; }

        public bool FitsOnScreen(Vector2 position)
        {
            Vector2 low = position - Tip;
            Vector2 high = low + Size;
            return low.x >= 0f && low.y >= 0f && high.x <= Screen.width && high.y <= Screen.height;
        }
    }
}
