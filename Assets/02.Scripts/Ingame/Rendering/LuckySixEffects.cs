using System.Collections.Generic;
using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 11절 LUCKY SIX 연출: 6이 나온 순간(적립 글자) → 튀어 오르는 순간 → 다시 떨어진 순간.
    public sealed class LuckySixEffects : ViewBase
    {
        private const string BonusPointsPrefix = "+";
        private const string TitleLabel = "LUCKY SIX!";
        private const float BonusHeightAboveDieFactor = 1f;
        private const float TitleHeightAboveDieFactor = 1.9f;

        [SerializeField] private Color _color = new Color(0.22f, 1f, 0.08f);
        [SerializeField] private Color _textColor = new Color(0.04f, 0.3f, 0.32f);
        [Tooltip("이번 굴림에서 처음 나온 6. 나머지는 아래 값으로 작게 낸다.")]
        [SerializeField]
        private FeelPulse _firstSixPulse = new FeelPulse(
            0.09f,
            0.05f,
            true,
            0.06f,
            new FeelBurst(true, Color.white, 28, 2.8f),
            new FeelBurst(false, new Color(1f, 0.9f, 0f), 14, 2.2f));
        [SerializeField]
        private FeelPulse _sixPulse = new FeelPulse(
            0.04f,
            0f,
            true,
            0f,
            new FeelBurst(true, Color.white, 8, 2f),
            new FeelBurst(false, new Color(1f, 0.9f, 0f), 3, 1.6f));
        [SerializeField] private FeelPulse _tossPulse = new FeelPulse(0f, 0f, true, 0f, new FeelBurst(true, Color.white, 4, 1.2f));
        [SerializeField] private FeelPulse _landPulse = new FeelPulse(0.05f, 0f, true, 0f, new FeelBurst(true, Color.white, 6, 1.8f));
        [SerializeField] private float _sixPopStrength = 1.6f;
        [SerializeField] private float _landPopStrength = 1.1f;
        [Tooltip("통이 꽉 차면(694개) 6이 평균 116개 나온다. 아래쪽부터 멈추므로 낮추면 위에서 튀는 주사위가 이펙트를 못 받는다.")]
        [SerializeField, Min(1)] private int _maxSparklingDicePerRoll = 140;
        [SerializeField, Min(0.01f)] private float _trailIntervalSeconds = 0.06f;
        [SerializeField] private float _trailSpeed = 0.35f;

        [Header("Audio")]
        [SerializeField] private SfxData _sixSfx;
        [Tooltip("한 굴림에서 6이 이어 나올수록 음이 올라간다.")]
        [SerializeField] private PitchLadderData _sixLadder;
        [SerializeField] private SfxData _tossSfx;

        private readonly HashSet<int> _sparklingDice = new HashSet<int>();
        private readonly List<int> _flyingDice = new List<int>();

        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IDiePopper _diePopper;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IFloatingTextSpawner _floatingTextSpawner;
        private ISfxPlayer _sfxPlayer;
        private int _sixCount;
        private float _trailElapsedSeconds;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubPoses poses,
            IDiePopper diePopper,
            IGameFeel gameFeel,
            IParticleBurstSpawner particleBurstSpawner,
            IFloatingTextSpawner floatingTextSpawner,
            ISfxPlayer sfxPlayer)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _diePopper = diePopper;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            _sfxPlayer = sfxPlayer;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnPhaseChanged += ResetForNextRoll;
            _rollEvents.OnLuckySixLanded += CelebrateSix;
            _rollEvents.OnLuckySixTossed += ShowToss;
            _rollEvents.OnDieRevealed += ShowRerolledLanding;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnPhaseChanged -= ResetForNextRoll;
            _rollEvents.OnLuckySixLanded -= CelebrateSix;
            _rollEvents.OnLuckySixTossed -= ShowToss;
            _rollEvents.OnDieRevealed -= ShowRerolledLanding;
        }

        private void Update()
        {
            if (_flyingDice.Count == 0)
            {
                return;
            }

            _trailElapsedSeconds += Time.deltaTime;
            if (_trailElapsedSeconds < _trailIntervalSeconds)
            {
                return;
            }

            _trailElapsedSeconds = 0f;
            foreach (int dieIndex in _flyingDice)
            {
                _particleBurstSpawner.Burst(_poses.GetDiePose(dieIndex).Position, _color, 1, _trailSpeed);
            }
        }

        private void ResetForNextRoll(RollPhase phase)
        {
            if (phase == RollPhase.Settling || phase == RollPhase.Scoring)
            {
                _sixCount = 0;
                _sparklingDice.Clear();
                _flyingDice.Clear();
            }
        }

        private void CelebrateSix(int dieIndex, RolledDie rolledDie)
        {
            DiePose pose = _poses.GetDiePose(dieIndex);
            bool isFirstSix = _sixCount == 0;
            _sfxPlayer.PlaySfx(_sixSfx, _sixLadder.ShapeAtStep(_sixCount));
            _diePopper.PopDie(dieIndex, _sixPopStrength);
            ShowTextAbove(pose, BonusPointsPrefix + NumberFormatter.Format(rolledDie.BonusPoints), BonusHeightAboveDieFactor);
            if (isFirstSix)
            {
                ShowTextAbove(pose, TitleLabel, TitleHeightAboveDieFactor);
            }

            if (_sixCount < _maxSparklingDicePerRoll)
            {
                _sparklingDice.Add(dieIndex);
                PlayPulse(isFirstSix ? _firstSixPulse : _sixPulse, pose);
            }

            _sixCount++;
        }

        private void ShowToss(int dieIndex)
        {
            _sfxPlayer.PlaySfx(_tossSfx);
            if (_sparklingDice.Contains(dieIndex))
            {
                _flyingDice.Add(dieIndex);
                PlayPulse(_tossPulse, _poses.GetDiePose(dieIndex));
            }
        }

        private void ShowRerolledLanding(int dieIndex, RolledDie rolledDie)
        {
            if (!rolledDie.IsLuckySixRerolled)
            {
                return;
            }

            _flyingDice.Remove(dieIndex);
            _diePopper.PopDie(dieIndex, _landPopStrength);
            if (_sparklingDice.Contains(dieIndex))
            {
                PlayPulse(_landPulse, _poses.GetDiePose(dieIndex));
            }
        }

        private void PlayPulse(FeelPulse pulse, DiePose pose)
        {
            pulse.Play(_gameFeel, _particleBurstSpawner, pose.Position, _color);
        }

        private void ShowTextAbove(DiePose pose, string label, float heightFactor)
        {
            _floatingTextSpawner.ShowText(label, _textColor, pose.Position + (Vector2.up * pose.Size * heightFactor));
        }
    }
}
