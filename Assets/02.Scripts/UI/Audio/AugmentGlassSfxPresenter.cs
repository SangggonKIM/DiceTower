using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 술잔과 얼음 소리. 술과 얼음이 실제로 움직인 순간에만 낸다.
    public sealed class AugmentGlassSfxPresenter : ViewBase
    {
        private const int FirstShownStackCount = 2;
        private const int NoFrame = -1;

        [Header("술")]
        [SerializeField] private SfxData _pourSfx;
        [SerializeField] private SfxData _fullSfx;
        [SerializeField] private SfxData _drainSfx;
        [Tooltip("잔 높이의 이 비율보다 적게 차오르면 소리를 내지 않는다.")]
        [SerializeField, Range(0f, 1f)] private float _smallestHeardRise = 0.03f;
        [Tooltip("차오름이 소리보다 먼저 끝났을 때 줄이는 시간(초).")]
        [SerializeField, Min(0f)] private float _pourEndFadeSeconds = 0.08f;
        [Tooltip("가득 찬 순간 따르는 소리를 줄이는 시간(초).")]
        [SerializeField, Min(0f)] private float _pourCutFadeSeconds = 0.05f;
        [Tooltip("연출 도중 화면이 닫혔을 때 줄이는 시간(초).")]
        [SerializeField, Min(0f)] private float _interruptFadeSeconds = 0.08f;

        [Header("얼음")]
        [SerializeField] private SfxData _iceDropSfx;
        [SerializeField] private SfxData _iceClinkSfx;
        [SerializeField] private SfxData _iceStackSfx;
        [Tooltip("+2가 첫 단계다. 반음 간격과 최고 음은 이 에셋에서 정한다.")]
        [SerializeField] private PitchLadderData _stackPitch;
        [Tooltip("얼음이 술에 떨어진 프레임에 중첩 숫자도 뜨면 중첩 소리를 늦추는 시간(초).")]
        [SerializeField, Min(0f)] private float _stackDelayAfterDropSeconds = 0.08f;

        private ISfxPlayer _sfxPlayer;
        private ILiquorEvents _liquor;
        private IAugmentIceEvents _ice;
        private Tween _delayedStack;
        private int _dropFrame = NoFrame;
        private int _stackCountThisFrame;

        public void Construct(ISfxPlayer sfxPlayer, ILiquorEvents liquor, IAugmentIceEvents ice)
        {
            _sfxPlayer = sfxPlayer;
            _liquor = liquor;
            _ice = ice;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _liquor.OnRiseStarted += PlayPour;
            _liquor.OnRiseEnded += EndPour;
            _liquor.OnBrimmed += PlayFull;
            _liquor.OnDrainStarted += PlayDrain;
            _liquor.OnInterrupted += Silence;
            _ice.OnIceSplashed += PlayIceDrop;
            _ice.OnIceHitFloor += PlayIceClink;
            _ice.OnIceStacked += QueueStack;
        }

        protected override void Unsubscribe()
        {
            _liquor.OnRiseStarted -= PlayPour;
            _liquor.OnRiseEnded -= EndPour;
            _liquor.OnBrimmed -= PlayFull;
            _liquor.OnDrainStarted -= PlayDrain;
            _liquor.OnInterrupted -= Silence;
            _ice.OnIceSplashed -= PlayIceDrop;
            _ice.OnIceHitFloor -= PlayIceClink;
            _ice.OnIceStacked -= QueueStack;
            Silence();
        }

        // 같은 프레임의 얼음 착지와 중첩은 어느 쪽이 먼저 알려질지 몰라서, 둘 다 들은 뒤 그 프레임 끝에 낸다.
        private void LateUpdate()
        {
            if (_stackCountThisFrame == 0)
            {
                return;
            }

            SfxShape shape = _stackPitch.ShapeAtStep(_stackCountThisFrame - FirstShownStackCount);
            _stackCountThisFrame = 0;
            if (_dropFrame != Time.frameCount)
            {
                _sfxPlayer.PlaySfxFromHit(_iceStackSfx, shape);
                return;
            }

            _delayedStack?.Kill();
            _delayedStack = DOVirtual.DelayedCall(_stackDelayAfterDropSeconds, () => _sfxPlayer.PlaySfxFromHit(_iceStackSfx, shape));
        }

        // 이미 나고 있으면 SfxData의 동시 재생 제한(1개, 최소 울림 시간)이 새 소리를 버린다.
        private void PlayPour(float rise)
        {
            if (rise >= _smallestHeardRise)
            {
                _sfxPlayer.PlaySfxFromHit(_pourSfx);
            }
        }

        private void EndPour()
        {
            _sfxPlayer.StopSfx(_pourSfx, _pourEndFadeSeconds);
        }

        private void PlayFull()
        {
            _sfxPlayer.StopSfx(_pourSfx, _pourCutFadeSeconds);
            _sfxPlayer.PlaySfxFromHit(_fullSfx);
        }

        private void PlayDrain()
        {
            _sfxPlayer.PlaySfxFromHit(_drainSfx);
        }

        private void PlayIceDrop()
        {
            _dropFrame = Time.frameCount;
            _sfxPlayer.PlaySfxFromHit(_iceDropSfx);
        }

        private void PlayIceClink()
        {
            _sfxPlayer.PlaySfxFromHit(_iceClinkSfx);
        }

        private void QueueStack(int stackCount)
        {
            _stackCountThisFrame = stackCount;
        }

        private void Silence()
        {
            _delayedStack?.Kill();
            _stackCountThisFrame = 0;
            _sfxPlayer.StopSfx(_pourSfx, _interruptFadeSeconds);
            _sfxPlayer.StopSfx(_drainSfx, _interruptFadeSeconds);
        }
    }
}
