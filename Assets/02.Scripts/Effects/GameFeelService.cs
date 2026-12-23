using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Effects
{
    // 흔들림·플래시는 프로토타입처럼 실제 시간으로 지수 감쇠하고, 히트스톱 동안은 게임 시간을 멈춘다.
    public sealed class GameFeelService : MonoBehaviour, IGameFeel, IGameSpeed
    {
        private const float ShakeDecayPerSecond = 9f;
        private const float FlashDecayPerSecond = 7f;
        private const float ShakeStopStrength = 0.002f;
        private const float FlashStopAlpha = 0.01f;

        [SerializeField] private Transform _shakeTarget;
        [SerializeField] private Image _flashImage;

        private Vector3 _shakeRestPosition;
        private float _decayingShakeStrength;
        private float _timedShakeStrength;
        private float _timedShakeSeconds;
        private float _timedShakeRemainingSeconds;
        private bool _isShaking;
        private Color _flashColor;
        private float _flashAlpha;
        private int _blinkEndFrame;
        private bool _isBlinking;
        private float _hitstopRemainingSeconds;
        private float _gameTimeScale = 1f;

        private float TimedShakeStrength
        {
            get { return _timedShakeRemainingSeconds > 0f ? _timedShakeStrength * _timedShakeRemainingSeconds / _timedShakeSeconds : 0f; }
        }

        public void AddScreenShake(float strength)
        {
            _decayingShakeStrength = Mathf.Max(_decayingShakeStrength, strength);
        }

        public void ShakeScreenFor(float strength, float seconds)
        {
            if (seconds <= 0f || strength < TimedShakeStrength)
            {
                return;
            }

            _timedShakeStrength = strength;
            _timedShakeSeconds = seconds;
            _timedShakeRemainingSeconds = seconds;
        }

        public void Hitstop(float seconds)
        {
            _hitstopRemainingSeconds = Mathf.Max(_hitstopRemainingSeconds, seconds);
            Time.timeScale = 0f;
        }

        public void FlashScreen(Color color, float alpha)
        {
            if (alpha < _flashAlpha)
            {
                return;
            }

            _flashColor = color;
            _flashAlpha = alpha;
            if (!_isBlinking)
            {
                DrawFlash(color, alpha);
            }
        }

        public void BlinkScreen(Color color, float alpha, int frameCount)
        {
            _isBlinking = true;
            _blinkEndFrame = Time.frameCount + frameCount;
            DrawFlash(color, alpha);
        }

        // 배속(SPEED)은 히트스톱이 끝난 뒤 돌아갈 게임 시간 배율이다.
        public void SetGameTimeScale(float timeScale)
        {
            _gameTimeScale = timeScale;
            if (_hitstopRemainingSeconds <= 0f)
            {
                Time.timeScale = timeScale;
            }
        }

        private void Awake()
        {
            _shakeRestPosition = _shakeTarget.localPosition;
            _flashImage.color = Color.clear;
        }

        private void Update()
        {
            float realDeltaTime = Time.unscaledDeltaTime;
            AdvanceHitstop(realDeltaTime);
            AdvanceShake(realDeltaTime);
            AdvanceFlash(realDeltaTime);
        }

        private void AdvanceHitstop(float realDeltaTime)
        {
            if (_hitstopRemainingSeconds <= 0f)
            {
                return;
            }

            _hitstopRemainingSeconds -= realDeltaTime;
            if (_hitstopRemainingSeconds <= 0f)
            {
                Time.timeScale = _gameTimeScale;
            }
        }

        private void AdvanceShake(float realDeltaTime)
        {
            float strength = Mathf.Max(_decayingShakeStrength, TimedShakeStrength);
            if (strength < ShakeStopStrength)
            {
                StopShake();
                return;
            }

            _isShaking = true;
            var offset = new Vector3(Random.Range(-strength, strength), Random.Range(-strength, strength), 0f);
            _shakeTarget.localPosition = _shakeRestPosition + offset;
            _decayingShakeStrength *= Mathf.Exp(-realDeltaTime * ShakeDecayPerSecond);
            _timedShakeRemainingSeconds -= realDeltaTime;
        }

        private void StopShake()
        {
            if (!_isShaking)
            {
                return;
            }

            _isShaking = false;
            _decayingShakeStrength = 0f;
            _timedShakeRemainingSeconds = 0f;
            _shakeTarget.localPosition = _shakeRestPosition;
        }

        private void AdvanceFlash(float realDeltaTime)
        {
            if (_isBlinking && Time.frameCount < _blinkEndFrame)
            {
                return;
            }

            if (!_isBlinking && _flashAlpha <= 0f)
            {
                return;
            }

            _isBlinking = false;
            _flashAlpha = _flashAlpha < FlashStopAlpha ? 0f : _flashAlpha * Mathf.Exp(-realDeltaTime * FlashDecayPerSecond);
            DrawFlash(_flashColor, _flashAlpha);
        }

        private void DrawFlash(Color color, float alpha)
        {
            _flashImage.color = new Color(color.r, color.g, color.b, alpha);
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }
    }
}
