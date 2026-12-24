using Game.Common;
using Game.Core;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // EXPLOSIVE 주사위가 옆 주사위의 눈을 올리는 소리. 한 굴림에서 이어 터질수록 음이 올라간다.
    public sealed class ExplosiveSfxPresenter : ViewBase
    {
        private const int NoFrame = -1;

        [SerializeField] private SfxData _burstSfx;
        [SerializeField] private PitchLadderData _burstLadder;

        private ISfxPlayer _sfxPlayer;
        private IRollFlowEvents _rollEvents;
        private int _burstCount;
        private int _lastBurstFrame = NoFrame;

        public void Construct(ISfxPlayer sfxPlayer, IRollFlowEvents rollEvents)
        {
            _sfxPlayer = sfxPlayer;
            _rollEvents = rollEvents;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnPhaseChanged += RestartLadder;
            _rollEvents.OnDieFaceRaised += PlayBurst;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnPhaseChanged -= RestartLadder;
            _rollEvents.OnDieFaceRaised -= PlayBurst;
        }

        private void RestartLadder(RollPhase phase)
        {
            if (phase == RollPhase.Settling)
            {
                _burstCount = 0;
            }
        }

        // 한 번 터지면 옆 주사위 여러 개의 눈이 같은 프레임에 오른다. 소리는 터질 때마다 한 번만 낸다.
        private void PlayBurst(DieFaceChange change)
        {
            if (_lastBurstFrame == Time.frameCount)
            {
                return;
            }

            _lastBurstFrame = Time.frameCount;
            _sfxPlayer.PlaySfx(_burstSfx, _burstLadder.ShapeAtStep(_burstCount), SfxSpan.From(SfxData.HitSecondsOf(_burstSfx)));
            _burstCount++;
        }
    }
}
