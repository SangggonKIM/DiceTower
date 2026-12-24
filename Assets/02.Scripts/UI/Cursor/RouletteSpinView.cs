using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 평소에는 천천히 돌다가, 누르고 있으면 점점 빨라지고, 떼면 힘껏 돌았다가 서서히 느려진다.
    public sealed class RouletteSpinView : MonoBehaviour
    {
        [SerializeField] private CursorSkinView _skin;
        [SerializeField] private Image _wheelImage;
        [Tooltip("한 바퀴를 고르게 나눈 그림.")]
        [SerializeField] private Sprite[] _turnFrames;
        [SerializeField] private float _idleTurnsPerSecond = 0.35f;
        [SerializeField] private float _heldTurnsPerSecond = 2.4f;
        [SerializeField] private float _releasedTurnsPerSecond = 3.2f;
        [SerializeField] private float _speedUpSeconds = 0.8f;
        [SerializeField] private float _slowDownSeconds = 1.6f;

        private float _turnsPerSecond;
        private float _turn;
        private Tween _changingSpeed;

        private void OnEnable()
        {
            _skin.OnPressed += SpeedUp;
            _skin.OnReleased += SpinAndSlowDown;
            _turnsPerSecond = _idleTurnsPerSecond;
        }

        private void OnDisable()
        {
            _skin.OnPressed -= SpeedUp;
            _skin.OnReleased -= SpinAndSlowDown;
            _changingSpeed?.Kill();
        }

        private void Update()
        {
            _turn = Mathf.Repeat(_turn + _turnsPerSecond * Time.unscaledDeltaTime, 1f);
            _wheelImage.sprite = _turnFrames[(int)(_turn * _turnFrames.Length) % _turnFrames.Length];
        }

        private void SpeedUp()
        {
            ChangeSpeed(_turnsPerSecond, _heldTurnsPerSecond, _speedUpSeconds, Ease.OutQuad);
        }

        private void SpinAndSlowDown()
        {
            ChangeSpeed(_releasedTurnsPerSecond, _idleTurnsPerSecond, _slowDownSeconds, Ease.OutCubic);
        }

        private void ChangeSpeed(float from, float to, float seconds, Ease ease)
        {
            _changingSpeed?.Kill();
            _changingSpeed = ValueTween.Create(from, to, seconds, turnsPerSecond => _turnsPerSecond = turnsPerSecond).SetEase(ease).SetUpdate(true);
        }
    }
}
