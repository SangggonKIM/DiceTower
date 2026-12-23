using System.Collections;
using UnityEngine;

namespace Game.Effects
{
    // 배경음을 물속에서 듣는 것처럼 먹먹하고 조금 작게 만든다. 히트스톱과 상관없이 실제 시간으로 바뀐다.
    public sealed class BgmMuffler
    {
        public const float OpenCutoffHz = 22000f;

        private readonly BgmMuffleSettings _settings;
        private readonly BgmChannel _bgmChannel;
        private readonly IBgmLowPass _lowPass;
        private readonly MonoBehaviour _coroutineHost;
        private float _muffleAmount;
        private float _targetAmount;
        private Coroutine _transition;

        public BgmMuffler(BgmMuffleSettings settings, BgmChannel bgmChannel, IBgmLowPass lowPass, MonoBehaviour coroutineHost)
        {
            _settings = settings;
            _bgmChannel = bgmChannel;
            _lowPass = lowPass;
            _coroutineHost = coroutineHost;
        }

        public void SetMuffled(bool isMuffled)
        {
            _targetAmount = isMuffled ? 1f : 0f;
            if (_transition == null && !Mathf.Approximately(_muffleAmount, _targetAmount))
            {
                _transition = _coroutineHost.StartCoroutine(FollowTarget());
            }
        }

        // 먹먹한 동안 새로 시작한 곡에도 필터가 걸리도록, 완전히 풀릴 때까지 매 프레임 적용한다.
        private IEnumerator FollowTarget()
        {
            do
            {
                float amountStep = _settings.TransitionSeconds > 0f ? Time.unscaledDeltaTime / _settings.TransitionSeconds : 1f;
                _muffleAmount = Mathf.MoveTowards(_muffleAmount, _targetAmount, amountStep);
                ApplyMuffle();
                yield return null;
            }
            while (_muffleAmount > 0f || _targetAmount > 0f);

            _transition = null;
        }

        // 귀는 음높이를 비율로 느끼므로 차단 주파수도 같은 비율로 내려야 고르게 잠긴다.
        private void ApplyMuffle()
        {
            _lowPass.SetCutoff(OpenCutoffHz * Mathf.Pow(_settings.CutoffHz / OpenCutoffHz, _muffleAmount));
            _bgmChannel.SetMuffleVolume(Mathf.Lerp(1f, _settings.VolumeRatio, _muffleAmount));
        }
    }
}
