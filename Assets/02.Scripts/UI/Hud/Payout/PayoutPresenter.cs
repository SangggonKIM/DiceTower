using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Game.UI
{
    // 기획서 4절 PAYOUT: 화살표 LED가 켜진다 → 동전이 무리 지어 떠날 때마다 이번 굴림 숫자가 줄어 사라진다 → 들어갈 때마다 총 재화가 오른다.
    public sealed class PayoutPresenter : MonoBehaviour, IPayoutEvents
    {
        [SerializeField] private RectTransform _coinTarget;
        [Tooltip("화살표 LED가 켜지고 첫 동전이 떠날 때까지.")]
        [SerializeField, Min(0f)] private float _ledLeadSeconds = 0.16f;
        [Header("동전 무리 (번 골드가 클수록 최소에서 최대로)")]
        [SerializeField, Min(1)] private int _minWaveCount = 5;
        [SerializeField, Min(1)] private int _maxWaveCount = 8;
        [SerializeField, Min(0.01f)] private float _waveSeconds = 0.09f;
        [SerializeField, Min(1)] private int _minCoinsPerWave = 1;
        [SerializeField, Min(1)] private int _maxCoinsPerWave = 5;
        [SerializeField, Min(0.05f)] private float _coinFlightSeconds = 0.34f;
        [Tooltip("같은 무리의 동전이 한 점에 겹치지 않게 흩는 거리(월드 유닛).")]
        [SerializeField, Min(0f)] private float _coinScatter = 0.24f;
        [SerializeField, Min(0f)] private float _coinScatterSeconds = 0.06f;
        [Tooltip("마지막 동전이 들어간 뒤 다음 굴림을 받을 때까지.")]
        [SerializeField, Min(0f)] private float _settleSeconds = 0.12f;

        private IFlyingIconSpawner _flyingIconSpawner;
        private RollResultView _rollResultView;
        private Sequence _launchSequence;
        private int _arrivedWaveCount;

        public event Action<Payout> OnPayoutStarted;

        public event Action<int, int> OnCoinWaveArrived;

        public event Action OnPayoutSkipped;

        public void Construct(IFlyingIconSpawner flyingIconSpawner, RollResultView rollResultView)
        {
            _flyingIconSpawner = flyingIconSpawner;
            _rollResultView = rollResultView;
        }

        public float CalculateSeconds(float intensity)
        {
            return _ledLeadSeconds + ((CountWaves(intensity) - 1) * _waveSeconds) + _coinFlightSeconds + _settleSeconds;
        }

        public void PayOut(double gold, float intensity)
        {
            _launchSequence?.Kill();
            _arrivedWaveCount = 0;
            OnPayoutStarted?.Invoke(new Payout(gold, intensity, CalculateSeconds(intensity)));
            int waveCount = CountWaves(intensity);
            int coinCount = Mathf.RoundToInt(Mathf.Lerp(_minCoinsPerWave, _maxCoinsPerWave, intensity));
            _launchSequence = DOTween.Sequence().AppendInterval(_ledLeadSeconds);
            for (int waveIndex = 0; waveIndex < waveCount; waveIndex++)
            {
                float drainedRatio = (waveIndex + 1f) / waveCount;
                _launchSequence.AppendCallback(() => LaunchWave(gold, drainedRatio, waveCount, coinCount));
                _launchSequence.AppendInterval(_waveSeconds);
            }

            _launchSequence.AppendCallback(_rollResultView.VanishGold);
        }

        public void SkipPayout()
        {
            OnPayoutSkipped?.Invoke();
        }

        private int CountWaves(float intensity)
        {
            return Mathf.RoundToInt(Mathf.Lerp(_minWaveCount, _maxWaveCount, intensity));
        }

        private void LaunchWave(double gold, float drainedRatio, int waveCount, int coinCount)
        {
            _rollResultView.DrainGold(gold * (1 - drainedRatio), drainedRatio, _waveSeconds);
            Vector3 from = _rollResultView.RollGoldPosition;
            Vector3 to = _coinTarget.position;
            _flyingIconSpawner.FlyIcon(FlyingIconKind.Coin, Color.white, from, to, 0f, _coinFlightSeconds, () => NotifyWaveArrived(waveCount));
            for (int coinIndex = 1; coinIndex < coinCount; coinIndex++)
            {
                float delaySeconds = Random.Range(0f, _coinScatterSeconds);
                _flyingIconSpawner.FlyIcon(FlyingIconKind.Coin, Color.white, from + Scatter(), to + Scatter(), delaySeconds, _coinFlightSeconds, null);
            }
        }

        private Vector3 Scatter()
        {
            return Random.insideUnitCircle * _coinScatter;
        }

        private void NotifyWaveArrived(int waveCount)
        {
            _arrivedWaveCount++;
            OnCoinWaveArrived?.Invoke(_arrivedWaveCount, waveCount);
        }

        private void OnDestroy()
        {
            _launchSequence?.Kill();
        }
    }
}
