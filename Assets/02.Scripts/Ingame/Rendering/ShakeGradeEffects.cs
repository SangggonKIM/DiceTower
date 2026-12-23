using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 5-1절 게이지 등급 연출: PERFECT는 퍼펙트 타격 연출 + 큰 파티클, GOOD은 초록 파티클.
    public sealed class ShakeGradeEffects : ViewBase
    {
        [SerializeField] private Vector2 _burstWorldPosition = new Vector2(-0.1f, 1.26f);
        [SerializeField]
        private ShakeGradeFeel[] _gradeFeels =
        {
            new ShakeGradeFeel("good", new Color(0.22f, 1f, 0.08f), new FeelPulse(0f, 0f, true, 0f, new FeelBurst(true, Color.white, 16, 1.92f)), false),
            new ShakeGradeFeel("perfect", new Color(1f, 0.9f, 0f), new FeelPulse(0f, 0f, true, 0f, new FeelBurst(true, Color.white, 40, 3.12f)), true),
        };

        private IChargeRollInput _chargeRollInput;
        private ISfxPlayer _sfxPlayer;
        private IPerfectHit _perfectHit;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;

        public void Construct(IChargeRollInput chargeRollInput, ISfxPlayer sfxPlayer, IPerfectHit perfectHit, IGameFeel gameFeel, IParticleBurstSpawner particleBurstSpawner)
        {
            _chargeRollInput = chargeRollInput;
            _sfxPlayer = sfxPlayer;
            _perfectHit = perfectHit;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _chargeRollInput.OnShakeGraded += PlayGradeFeel;
        }

        protected override void Unsubscribe()
        {
            _chargeRollInput.OnShakeGraded -= PlayGradeFeel;
        }

        private void PlayGradeFeel(RollShake shake)
        {
            foreach (ShakeGradeFeel gradeFeel in _gradeFeels)
            {
                if (gradeFeel.GradeId == shake.Grade.Id)
                {
                    PlayGradeHit(gradeFeel);
                    gradeFeel.Pulse.Play(_gameFeel, _particleBurstSpawner, _burstWorldPosition, gradeFeel.Color);
                    return;
                }
            }
        }

        private void PlayGradeHit(ShakeGradeFeel gradeFeel)
        {
            if (gradeFeel.IsPerfectHit)
            {
                _perfectHit.PlayPerfectHit();
            }
            else if (gradeFeel.Sfx != null)
            {
                _sfxPlayer.PlaySfx(gradeFeel.Sfx);
            }
        }
    }
}
