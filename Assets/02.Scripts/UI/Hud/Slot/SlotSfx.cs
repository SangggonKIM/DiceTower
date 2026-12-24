using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 레버 → 릴이 칸을 넘기는 틱 → 릴이 하나씩 서는 소리 → 등급별 당첨 소리. 빨라지는 속도가 게이지를 따라야 해서 릴 소리는 루프가 아니라 짧은 틱을 잇는다.
    public sealed class SlotSfx : MonoBehaviour
    {
        [SerializeField] private SfxData _leverSfx;
        [SerializeField] private SfxData _tickSfx;
        [SerializeField] private SfxIntensityData _tickIntensity;
        [SerializeField, Min(0.02f)] private float _slowestTickSeconds = 0.13f;
        [SerializeField, Min(0.02f)] private float _fastestTickSeconds = 0.06f;
        [SerializeField] private SfxData _reelStopSfx;
        [Tooltip("릴이 하나 설 때마다 올라가는 음.")]
        [SerializeField] private PitchLadderData _reelStopLadder;
        [Tooltip("당첨 뒤 글자 물결이 다시 지나갈 때 켜지는 전구 소리.")]
        [SerializeField] private SfxData _letterWaveSfx;
        [SerializeField] private PitchLadderData _letterWaveLadder;

        private ISfxPlayer _sfxPlayer;
        private float _secondsToNextTick;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void PlayLever()
        {
            _secondsToNextTick = _slowestTickSeconds;
            _sfxPlayer.PlaySfx(_leverSfx);
        }

        public void TickWhileSpinning(float intensity)
        {
            _secondsToNextTick -= Time.unscaledDeltaTime;
            if (_secondsToNextTick > 0f)
            {
                return;
            }

            _secondsToNextTick = Mathf.Lerp(_slowestTickSeconds, _fastestTickSeconds, intensity);
            _sfxPlayer.PlaySfx(_tickSfx, _tickIntensity.ShapeAtIntensity(intensity));
        }

        public void PlayReelStop(int reelIndex)
        {
            _sfxPlayer.PlaySfx(_reelStopSfx, _reelStopLadder.ShapeAtStep(reelIndex));
        }

        public void PlayPayout(SlotGradeTier tier)
        {
            if (tier.PayoutSfx != null)
            {
                _sfxPlayer.PlaySfx(tier.PayoutSfx);
            }
        }

        // 첫 물결은 당첨 소리와 같은 순간이라 겹치지 않게 비운다.
        public void PlayLetterWave(int waveIndex)
        {
            if (waveIndex > 0)
            {
                _sfxPlayer.PlaySfx(_letterWaveSfx, _letterWaveLadder.ShapeAtStep(waveIndex - 1));
            }
        }
    }
}
