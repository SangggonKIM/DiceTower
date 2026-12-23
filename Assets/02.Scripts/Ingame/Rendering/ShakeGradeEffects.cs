using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 5-1절 게이지 등급 연출: PERFECT는 노란 플래시 + 히트스톱 0.08초 + 큰 파티클, GOOD은 초록 파티클.
    public sealed class ShakeGradeEffects : ViewBase
    {
        [SerializeField] private Vector2 _burstWorldPosition = new Vector2(-0.1f, 1.26f);
        [SerializeField]
        private ShakeGradeFeel[] _gradeFeels =
        {
            new ShakeGradeFeel("good", new Color(0.22f, 1f, 0.08f), new FeelPulse(0f, 0f, true, 0f, new FeelBurst(true, Color.white, 16, 1.92f))),
            new ShakeGradeFeel("perfect", new Color(1f, 0.9f, 0f), new FeelPulse(0f, 0.35f, true, 0.08f, new FeelBurst(true, Color.white, 40, 3.12f))),
        };

        private IChargeRollInput _chargeRollInput;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;

        public void Construct(IChargeRollInput chargeRollInput, IGameFeel gameFeel, IParticleBurstSpawner particleBurstSpawner)
        {
            _chargeRollInput = chargeRollInput;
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
                    gradeFeel.Pulse.Play(_gameFeel, _particleBurstSpawner, _burstWorldPosition, gradeFeel.Color);
                    return;
                }
            }
        }
    }
}
