using System.Collections;
using UnityEngine;

namespace Game.Effects
{
    // 히트스톱(timeScale 0)과 함께 불리므로 실제 시간으로 움직인다.
    public sealed class BgmDucker
    {
        private const float FullVolume = 1f;

        private readonly BgmDuckSettings _settings;
        private readonly BgmChannel _bgmChannel;
        private readonly MonoBehaviour _coroutineHost;
        private Coroutine _ducking;

        public BgmDucker(BgmDuckSettings settings, BgmChannel bgmChannel, MonoBehaviour coroutineHost)
        {
            _settings = settings;
            _bgmChannel = bgmChannel;
            _coroutineHost = coroutineHost;
        }

        public void Duck()
        {
            if (_ducking != null)
            {
                _coroutineHost.StopCoroutine(_ducking);
            }

            _ducking = _coroutineHost.StartCoroutine(HoldAndRecover());
        }

        private IEnumerator HoldAndRecover()
        {
            float duckedVolume = AudioManager.ConvertToLinearVolume(-_settings.ReductionDecibels);
            _bgmChannel.SetDuckVolume(duckedVolume);
            yield return new WaitForSecondsRealtime(_settings.HoldSeconds);

            for (float elapsed = 0f; elapsed < _settings.RecoverSeconds; elapsed += Time.unscaledDeltaTime)
            {
                _bgmChannel.SetDuckVolume(Mathf.Lerp(duckedVolume, FullVolume, elapsed / _settings.RecoverSeconds));
                yield return null;
            }

            _bgmChannel.SetDuckVolume(FullVolume);
            _ducking = null;
        }
    }
}
