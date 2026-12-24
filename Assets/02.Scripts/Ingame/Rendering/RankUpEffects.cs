using System.Collections.Generic;
using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 7절 Genesis 승급과 승급 상점: 한 등급 오른 주사위에 금색 빔과 RANK UP 글자를 띄우고, 잠깐 뒤 새 등급의 모습으로 바꾼다.
    // 승급 상점 MAX는 한 번에 수백 개가 오를 수 있어서 단계마다 최대 MaxEffectsPerStep개만 띄운다(WebGL 파티클·글자 부담, 19-4절 30개 제한과 같은 기준).
    public sealed class RankUpEffects : ViewBase
    {
        private const string RankUpLabel = "RANK UP";
        private const float TextHeightAboveDieFactor = 1.1f;
        private const float HalfSizeFactor = 0.5f;
        private const float LookChangePopStrength = 1f;
        private const int MaxEffectsPerStep = 3;

        [SerializeField] private Color _beamColor = new Color(1f, 0.77f, 0f, 1f);
        [SerializeField] private RarityTextColorTable _textColors;
        [SerializeField] private float _beamWidthPerDieSize = 1.4f;
        [SerializeField] private float _beamHeight = 3f;
        [SerializeField] private FeelBurst _burst = new FeelBurst(false, new Color(1f, 0.77f, 0f), 10, 1.2f);
        [SerializeField] private SfxData _rankUpSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private readonly Dictionary<int, DiceRow> _rankedUpDiceByIndex = new Dictionary<int, DiceRow>();
        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IRankUpLook _rankUpLook;
        private IDiePopper _diePopper;
        private IBeamSpawner _beamSpawner;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IFloatingTextSpawner _floatingTextSpawner;
        private RankUpCascade _cascade;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubPoses poses,
            IRankUpLook rankUpLook,
            IDiePopper diePopper,
            IBeamSpawner beamSpawner,
            IParticleBurstSpawner particleBurstSpawner,
            IFloatingTextSpawner floatingTextSpawner,
            ISfxPlayer sfxPlayer)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _rankUpLook = rankUpLook;
            _diePopper = diePopper;
            _beamSpawner = beamSpawner;
            _particleBurstSpawner = particleBurstSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            _cascade = new RankUpCascade(_syncTimings.RankUp, sfxPlayer, _rankUpSfx, ShowBeams, ChangeLook);
            CompleteBinding();
        }

        public void PlayRankUp(int dieIndex, DiceRow dice)
        {
            _rankedUpDiceByIndex[dieIndex] = dice;
            _rankUpLook.HoldPreviousLook(dieIndex);
            _cascade.Add(dieIndex);
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDieRankedUp += PlayRankUp;
            _rollEvents.OnPhaseChanged += FinishBeforeSettling;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDieRankedUp -= PlayRankUp;
            _rollEvents.OnPhaseChanged -= FinishBeforeSettling;
            _cascade.CancelScheduled();
        }

        private void LateUpdate()
        {
            _cascade?.StartAdded();
        }

        // 던진 뒤에는 눈 공개 연출이 이어지므로, 자동 굴림이 바로 시작돼도 새 등급의 모습으로 굴러가게 한다.
        private void FinishBeforeSettling(RollPhase phase)
        {
            if (phase == RollPhase.Settling)
            {
                _cascade.StartAdded();
                _cascade.FinishAll();
            }
        }

        private void ShowBeams(IReadOnlyList<int> dieIndices)
        {
            int effectCount = Mathf.Min(dieIndices.Count, MaxEffectsPerStep);
            for (int order = 0; order < effectCount; order++)
            {
                ShowBeam(dieIndices[order]);
            }
        }

        private void ShowBeam(int dieIndex)
        {
            if (dieIndex >= _poses.DieCount)
            {
                return;
            }

            DiePose pose = _poses.GetDiePose(dieIndex);
            Vector2 bottom = pose.Position + (Vector2.down * pose.Size * HalfSizeFactor);
            _beamSpawner.ShowBeam(bottom, pose.Size * _beamWidthPerDieSize, _beamHeight, _beamColor);
            _burst.Emit(_particleBurstSpawner, pose.Position, _beamColor);
            Color textColor = _textColors.FindColor(_rankedUpDiceByIndex[dieIndex].Rarity);
            _floatingTextSpawner.ShowText(RankUpLabel, textColor, pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor));
        }

        private void ChangeLook(int dieIndex)
        {
            _rankUpLook.ShowCurrentLook(dieIndex);
            _diePopper.PopDie(dieIndex, LookChangePopStrength);
        }
    }
}
