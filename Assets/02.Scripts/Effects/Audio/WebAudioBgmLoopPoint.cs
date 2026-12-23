#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;

namespace Game.Effects
{
    // WebGL용 AAC는 클립 맨 앞 약 0.01초가 비어서, 처음으로 돌아갈 때는 끝에 겹쳐 둔 만큼 앞을 건너뛴다(BgmWebAudio.jslib).
    public sealed class WebAudioBgmLoopPoint : IBgmLoopPoint
    {
        public void SetLoopOverlap(float overlapSeconds)
        {
            BgmWebAudioSetLoopOverlap(overlapSeconds);
        }

        [DllImport("__Internal")]
        private static extern void BgmWebAudioSetLoopOverlap(float overlapSeconds);
    }
}
#endif
