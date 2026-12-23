#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace Game.Effects
{
    // WebGL은 AudioLowPassFilter와 믹서 효과를 지원하지 않아서 브라우저의 Web Audio 필터를 배경음 출력에 끼운다(BgmWebAudio.jslib).
    public sealed class WebAudioBgmLowPass : IBgmLowPass
    {
        public void SetCutoff(float cutoffHz)
        {
            BgmWebAudioSetCutoff(cutoffHz);
        }

        [DllImport("__Internal")]
        private static extern void BgmWebAudioSetCutoff(float cutoffHz);
    }
}
#endif
