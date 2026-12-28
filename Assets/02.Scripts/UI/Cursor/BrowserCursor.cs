#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Game.UI
{
    // 브라우저가 직접 그리는 커서. 게임 프레임을 기다리지 않아 마우스에 바로 붙는다.
    public static class BrowserCursor
    {
        // 브라우저는 이보다 큰 커서 그림을 무시한다(CSS px).
        public const int LargestSize = 128;

#if UNITY_WEBGL && !UNITY_EDITOR
        public const bool IsAvailable = true;

        // CSS 1px이 차지하는 화면 픽셀 수.
        public static float PixelDensity
        {
            get { return GetGameCursorDensity(); }
        }

        public static int Register(byte[] png, int tipX, int tipYFromTop)
        {
            return RegisterGameCursor(png, png.Length, tipX, tipYFromTop);
        }

        public static void Forget(int id)
        {
            ForgetGameCursor(id);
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
        private static extern float GetGameCursorDensity();

        [DllImport("__Internal")]
        private static extern void ForgetGameCursor(int id);

        [DllImport("__Internal")]
        private static extern int RegisterGameCursor(byte[] png, int length, int tipX, int tipY);

        [DllImport("__Internal")]
        private static extern int ShowGameCursor(int id);

        [DllImport("__Internal")]
        private static extern void HideGameCursor();
#else
        public const bool IsAvailable = false;

        public static float PixelDensity
        {
            get { return 1f; }
        }

        public static int Register(byte[] png, int tipX, int tipYFromTop)
        {
            return 0;
        }

        public static void Forget(int id)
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
