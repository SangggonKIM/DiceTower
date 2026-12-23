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
        private float _shakeStrength;
        private float _flashAlpha;
        private float _hitstopRemainingSeconds;
        private float _gameTimeScale = 1f;

        public void AddScreenShake(float strength)
        {
            _shakeStrength = Mathf.Max(_shakeStrength, strength);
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

            _flashAlpha = alpha;
            _flashImage.color = new Color(color.r, color.g, color.b, alpha);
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
            if (_shakeStrength <= 0f)
            {
                return;
            }

            if (_shakeStrength < ShakeStopStrength)
            {
                _shakeStrength = 0f;
                _shakeTarget.localPosition = _shakeRestPosition;
                return;
            }

            var offset = new Vector3(Random.Range(-_shakeStrength, _shakeStrength), Random.Range(-_shakeStrength, _shakeStrength), 0f);
            _shakeTarget.localPosition = _shakeRestPosition + offset;
            _shakeStrength *= Mathf.Exp(-realDeltaTime * ShakeDecayPerSecond);
        }

        private void AdvanceFlash(float realDeltaTime)
        {
            if (_flashAlpha <= 0f)
            {
                return;
            }

            _flashAlpha = _flashAlpha < FlashStopAlpha ? 0f : _flashAlpha * Mathf.Exp(-realDeltaTime * FlashDecayPerSecond);
            Color color = _flashImage.color;
            color.a = _flashAlpha;
            _flashImage.color = color;
        }

        private void OnDestroy()
        {
            Time.timeScale = 1f;
        }
    }
}
