using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Game.UI
{
    // 마우스가 게임 화면 위에 있는지 알려 준다.
    // 웹에서는 캔버스 밖으로 나가면 마지막 위치가 그대로 남아, 위치만 봐서는 나간 것을 알 수 없다.
    public static class PointerPresence
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        public static bool IsOverGame(Vector2 pointerPosition)
        {
            return IsPointerOverCanvas() != 0;
        }

        [DllImport("__Internal")]
        private static extern int IsPointerOverCanvas();
#else
        public static bool IsOverGame(Vector2 pointerPosition)
        {
            return new Rect(0f, 0f, Screen.width, Screen.height).Contains(pointerPosition);
        }
#endif
    }
}
