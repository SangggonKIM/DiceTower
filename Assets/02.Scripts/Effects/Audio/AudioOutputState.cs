#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Game.Effects
{
    // 브라우저는 첫 입력 전까지 소리를 막는다. 그 전에 재생하면 들리지 않는 동안 인트로가 지나가 버린다.
    public static class AudioOutputState
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        public static bool IsRunning
        {
            get { return BgmWebAudioIsRunning() != 0; }
        }

        [DllImport("__Internal")]
        private static extern int BgmWebAudioIsRunning();
#else
        public static bool IsRunning
        {
            get { return true; }
        }
#endif
    }
}
