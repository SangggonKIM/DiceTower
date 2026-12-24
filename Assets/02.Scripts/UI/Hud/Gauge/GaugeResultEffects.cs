using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 손을 뗀 순간의 등급별 연출. 던지기와 동시에 흐르고 던지기를 늦추지 않는다.
    public sealed class GaugeResultEffects : MonoBehaviour
    {
        [SerializeField] private JackpotDialView _dial;
        [SerializeField] private GaugePlateView _plate;
        [SerializeField] private GaugeSfx _sfx;

        [Header("약함")]
        [SerializeField, Min(0.01f)] private float _dropSeconds = 0.25f;

        [Header("GOOD")]
        [SerializeField, Min(0.01f)] private float _goodSeconds = 0.4f;
        [SerializeField, Min(1)] private int _goodBlinks = 2;
        [SerializeField, Min(1f)] private float _multiplierPeakScale = 1.6f;

        [Header("PERFECT")]
        [SerializeField, Min(0.01f)] private float _perfectSeconds = 0.7f;
        [SerializeField, Min(0f)] private float _hitstopSeconds = 0.08f;
        [SerializeField, Min(0.01f)] private float _chaseSeconds = 0.4f;
        [SerializeField] private PieceBurstView _stars;
        [SerializeField, Range(8, 12)] private int _starCount = 10;
        [SerializeField, Min(0f)] private float _starDistance = 210f;
        [Tooltip("간판의 DICE TOWER 글자 위에 겹친 빛.")]
        [SerializeField] private SpriteRenderer _signGlow;
        [SerializeField, Min(0.01f)] private float _signFlashSeconds = 0.35f;

        [Header("TOO HARD")]
        [SerializeField, Min(0.01f)] private float _tooHardSeconds = 0.4f;
        [Tooltip("손을 뗀 뒤 바늘이 오른쪽 끝에 처음 부딪히기까지.")]
        [SerializeField, Min(0.01f)] private float _slamSeconds = 0.06f;
        [Tooltip("첫 충돌 뒤 다시 부딪히는 시각. sfx_gauge_too_hard에 든 튕기는 소리에 맞춘 값이다.")]
        [SerializeField] private float[] _bounceContactSeconds = { 0.075f, 0.116f };
        [SerializeField] private float[] _bounceDegrees = { 16f, 8f };
        [SerializeField, Min(1)] private int _tooHardBlinks = 3;

        private IGameFeel _gameFeel;
        private Sequence _playing;
        private Tween _signFlashing;

        public void Construct(IGameFeel gameFeel)
        {
            _gameFeel = gameFeel;
        }

        public void Play(GaugeGradeLook look, float judgedTurn, Action onFinished)
        {
            Cancel();
            _playing = CreateMotion(look, judgedTurn).OnComplete(() => onFinished()).SetUpdate(true);
        }

        // 시퀀스에 예약된 소리도 함께 사라진다.
        public void Cancel()
        {
            _playing?.Kill();
            _dial.HideChasingLight();
            _plate.Multiplier.localScale = Vector3.one;
        }

        private void OnDisable()
        {
            _signFlashing?.Kill();
            SetSignGlow(0f);
        }

        private Sequence CreateMotion(GaugeGradeLook look, float judgedTurn)
        {
            switch (look.ResultMotion)
            {
                case GaugeResultMotion.DropNeedle:
                    return DropNeedle(judgedTurn);
                case GaugeResultMotion.BlinkSector:
                    return BlinkSector(look.GradeId, _goodBlinks, _goodSeconds)
                        .Insert(0f, ScalePulse.PlayBounce(_plate.Multiplier, 1f, _multiplierPeakScale, _goodSeconds));
                case GaugeResultMotion.LightAllBulbs:
                    return LightAllBulbs();
                case GaugeResultMotion.SlamNeedle:
                    return SlamNeedle(look.GradeId, judgedTurn);
                default:
                    throw new InvalidOperationException($"게이지 결과 연출 {look.ResultMotion}이 없다.");
            }
        }

        private Sequence DropNeedle(float judgedTurn)
        {
            _sfx.PlayWeakDrop();
            return DOTween.Sequence().Append(ValueTween.Create(judgedTurn, 0f, _dropSeconds, turn =>
            {
                _dial.PointNeedle(turn);
                _dial.LightBulbsUpTo(turn);
            }).SetEase(Ease.InQuad));
        }

        private Sequence LightAllBulbs()
        {
            _sfx.PlayPerfectRelease();
            _gameFeel.Hitstop(_hitstopSeconds);
            return DOTween.Sequence()
                .InsertCallback(_hitstopSeconds, () =>
                {
                    _dial.LightBulbsFromCenter(1f);
                    _sfx.PlayBulbsLightUp();
                    _stars.Burst(_starCount, _starDistance);
                    FlashSign();
                })
                .Insert(_hitstopSeconds, ValueTween.Create(0f, 1f, _chaseSeconds, _dial.ShowChasingLight))
                .InsertCallback(_perfectSeconds, _dial.HideChasingLight);
        }

        private Sequence SlamNeedle(string gradeId, float judgedTurn)
        {
            float lastTurn = JackpotDialView.LastTurn;
            Sequence slamming = BlinkSector(gradeId, _tooHardBlinks, _tooHardSeconds)
                .Insert(0f, ValueTween.Create(judgedTurn, lastTurn, _slamSeconds, _dial.PointNeedle).SetEase(Ease.InQuad));
            _sfx.InsertTooHardHit(slamming, _slamSeconds);
            float contactTime = 0f;
            for (int bounceIndex = 0; bounceIndex < _bounceContactSeconds.Length; bounceIndex++)
            {
                float height = _bounceDegrees[bounceIndex];
                float bounceSeconds = _bounceContactSeconds[bounceIndex] - contactTime;
                slamming.Insert(_slamSeconds + contactTime, ValueTween.Create(0f, 1f, bounceSeconds, progress =>
                    _dial.PointNeedle(lastTurn - (height * 4f * progress * (1f - progress)))));
                contactTime = _bounceContactSeconds[bounceIndex];
            }

            return slamming;
        }

        private Sequence BlinkSector(string gradeId, int blinkCount, float seconds)
        {
            Sequence blinking = DOTween.Sequence();
            float halfBlink = seconds / (blinkCount * 2);
            for (int blinkIndex = 0; blinkIndex < blinkCount; blinkIndex++)
            {
                float offTime = blinkIndex * 2 * halfBlink;
                blinking.InsertCallback(offTime, () => _dial.SetSectorLit(gradeId, false));
                blinking.InsertCallback(offTime + halfBlink, () => _dial.SetSectorLit(gradeId, true));
            }

            return blinking.AppendInterval(halfBlink);
        }

        // 게이지가 먼저 사라지거나 다시 충전해도 간판 빛은 스스로 꺼진다.
        private void FlashSign()
        {
            _signFlashing?.Kill();
            _signFlashing = ValueTween.Create(1f, 0f, _signFlashSeconds, SetSignGlow).SetEase(Ease.InQuad).SetUpdate(true);
        }

        private void SetSignGlow(float alpha)
        {
            if (_signGlow == null)
            {
                return;
            }

            Color color = _signGlow.color;
            color.a = alpha;
            _signGlow.color = color;
        }
    }
}
