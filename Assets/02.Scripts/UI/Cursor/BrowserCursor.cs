#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Game.UI
{
    // 브라우저가 직접 그리는 커서. 게임 프레임을 기다리지 않아 마우스에 바로 붙는다.
    public static class BrowserCursor
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        public const bool IsAvailable = true;

        public static void Register(int id, byte[] png, int tipX, int tipYFromTop)
        {
            RegisterGameCursor(id, png, png.Length, tipX, tipYFromTop);
        }

        public static bool TryShow(int id)
        {
            return ShowGameCursor(id) != 0;
        }

        public static void Hide()
        {
            HideGameCursor();
        }

        [DllImport("__Internal")]
        private static extern void RegisterGameCursor(int id, byte[] png, int length, int tipX, int tipY);

        [DllImport("__Internal")]
        private static extern int ShowGameCursor(int id);

        [DllImport("__Internal")]
        private static extern void HideGameCursor();
#else
        public const bool IsAvailable = false;

        public static void Register(int id, byte[] png, int tipX, int tipYFromTop)
        {
        }

        public static bool TryShow(int id)
        {
            return false;
        }

        public static void Hide()
        {
        }
#endif
    }
}
