using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 상자에서 뿜어 올라 화면 아래로 떨어지는 코인. 코인은 씬에 미리 놓아 두고 돌려 쓴다.
    public sealed class LootCoinFountain : MonoBehaviour
    {
        [SerializeField] private Image[] _coins;
        [SerializeField] private Sprite[] _spinFrames;
        [SerializeField] private Vector2 _riseSpeedRange = new Vector2(900f, 1900f);
        [SerializeField, Min(0f)] private float _sideSpeed = 900f;
        [SerializeField, Min(0f)] private float _gravity = 3400f;
        [SerializeField] private Vector2 _spinFramesPerSecondRange = new Vector2(14f, 30f);
        [Tooltip("이 높이(이 오브젝트 기준 px) 아래로 떨어지면 사라진다.")]
        [SerializeField] private float _vanishHeight = -420f;

        private Flight[] _flights;
        private int _nextCoin;

        public void Burst(int coinCount)
        {
            for (int count = 0; count < coinCount; count++)
            {
                _flights[_nextCoin] = new Flight
                {
                    Velocity = new Vector2(Random.Range(-_sideSpeed, _sideSpeed), Random.Range(_riseSpeedRange.x, _riseSpeedRange.y)),
                    SpinFrame = Random.Range(0, _spinFrames.Length),
                    SpinFramesPerSecond = Random.Range(_spinFramesPerSecondRange.x, _spinFramesPerSecondRange.y),
                };
                _coins[_nextCoin].rectTransform.anchoredPosition = Vector2.zero;
                _coins[_nextCoin].enabled = true;
                _nextCoin = (_nextCoin + 1) % _coins.Length;
            }
        }

        public void Clear()
        {
            foreach (Image coin in _coins)
            {
                coin.enabled = false;
            }
        }

        private void Awake()
        {
            _flights = new Flight[_coins.Length];
            Clear();
        }

        private void OnDisable()
        {
            Clear();
        }

        private void Update()
        {
            float deltaTime = Time.unscaledDeltaTime;
            for (int coinIndex = 0; coinIndex < _coins.Length; coinIndex++)
            {
                if (_coins[coinIndex].enabled)
                {
                    AdvanceCoin(_coins[coinIndex], ref _flights[coinIndex], deltaTime);
                }
            }
        }

        private void AdvanceCoin(Image coin, ref Flight flight, float deltaTime)
        {
            flight.Velocity += Vector2.down * (_gravity * deltaTime);
            flight.SpinFrame = Mathf.Repeat(flight.SpinFrame + (flight.SpinFramesPerSecond * deltaTime), _spinFrames.Length);
            Vector2 position = coin.rectTransform.anchoredPosition + (flight.Velocity * deltaTime);
            coin.rectTransform.anchoredPosition = position;
            coin.sprite = _spinFrames[Mathf.Min((int)flight.SpinFrame, _spinFrames.Length - 1)];
            coin.enabled = position.y > _vanishHeight;
        }

        private struct Flight
        {
            public Vector2 Velocity;
            public float SpinFrame;
            public float SpinFramesPerSecond;
        }
    }
}
