using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 7절 Genesis 승급: 통이 꽉 차서 한 등급 오른 주사위에 금색 빔과 RANK UP 글자를 띄운다.
    public sealed class RankUpEffects : ViewBase
    {
        private const string RankUpLabel = "RANK UP";
        private const float TextHeightAboveDieFactor = 1.1f;
        private const float HalfSizeFactor = 0.5f;

        [SerializeField] private Color _beamColor = new Color(1f, 0.77f, 0f, 1f);
        [SerializeField] private float _beamWidthPerDieSize = 1.4f;
        [SerializeField] private float _beamHeight = 3f;
        [SerializeField] private FeelBurst _burst = new FeelBurst(false, new Color(1f, 0.77f, 0f), 10, 1.2f);

        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IBeamSpawner _beamSpawner;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IFloatingTextSpawner _floatingTextSpawner;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubPoses poses,
            IBeamSpawner beamSpawner,
            IParticleBurstSpawner particleBurstSpawner,
            IFloatingTextSpawner floatingTextSpawner)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _beamSpawner = beamSpawner;
            _particleBurstSpawner = particleBurstSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDieRankedUp += PlayRankUp;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDieRankedUp -= PlayRankUp;
        }

        private void PlayRankUp(int dieIndex, DiceRow dice)
        {
            DiePose pose = _poses.GetDiePose(dieIndex);
            Vector2 bottom = pose.Position + (Vector2.down * pose.Size * HalfSizeFactor);
            _beamSpawner.ShowBeam(bottom, pose.Size * _beamWidthPerDieSize, _beamHeight, _beamColor);
            _burst.Emit(_particleBurstSpawner, pose.Position, _beamColor);
            Color diceColor = ColorUtility.TryParseHtmlString(dice.Color, out Color parsedColor) ? parsedColor : _beamColor;
            _floatingTextSpawner.ShowText(RankUpLabel, diceColor, pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor));
        }
    }
}
