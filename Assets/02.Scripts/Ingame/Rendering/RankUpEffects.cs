using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 7절 Genesis 승급과 승급 상점: 한 등급 오른 주사위에 금색 빔과 RANK UP 글자를 띄운다.
    // 승급 상점 MAX는 한 번에 수백 개가 오를 수 있어서 같은 프레임에는 최대 MaxEffectsPerFrame개만 띄운다(WebGL 파티클·글자 부담, 19-4절 30개 제한과 같은 기준).
    public sealed class RankUpEffects : ViewBase
    {
        private const string RankUpLabel = "RANK UP";
        private const float TextHeightAboveDieFactor = 1.1f;
        private const float HalfSizeFactor = 0.5f;
        private const int MaxEffectsPerFrame = 30;

        [SerializeField] private Color _beamColor = new Color(1f, 0.77f, 0f, 1f);
        [SerializeField] private float _beamWidthPerDieSize = 1.4f;
        [SerializeField] private float _beamHeight = 3f;
        [SerializeField] private FeelBurst _burst = new FeelBurst(false, new Color(1f, 0.77f, 0f), 10, 1.2f);

        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IBeamSpawner _beamSpawner;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IFloatingTextSpawner _floatingTextSpawner;
        private int _effectFrame = -1;
        private int _effectCountInFrame;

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
            if (!TryReserveEffectSlot())
            {
                return;
            }

            DiePose pose = _poses.GetDiePose(dieIndex);
            Vector2 bottom = pose.Position + (Vector2.down * pose.Size * HalfSizeFactor);
            _beamSpawner.ShowBeam(bottom, pose.Size * _beamWidthPerDieSize, _beamHeight, _beamColor);
            _burst.Emit(_particleBurstSpawner, pose.Position, _beamColor);
            Color diceColor = ColorUtility.TryParseHtmlString(dice.Color, out Color parsedColor) ? parsedColor : _beamColor;
            _floatingTextSpawner.ShowText(RankUpLabel, diceColor, pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor));
        }

        private bool TryReserveEffectSlot()
        {
            if (_effectFrame != Time.frameCount)
            {
                _effectFrame = Time.frameCount;
                _effectCountInFrame = 0;
            }

            _effectCountInFrame++;
            return _effectCountInFrame <= MaxEffectsPerFrame;
        }
    }
}
