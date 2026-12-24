using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 구매 수량을 올릴 때 도미노가 흔들리고 주사위가 찰랑인다. 한 번에 많이 올릴수록 크다.
    public sealed class QuantityRaiseEffects : MonoBehaviour
    {
        private const float RattleFadeSeconds = 0.08f;
        private const int PanelShakeVibrato = 14;

        [SerializeField] private DiceQuantityView _quantityView;
        [SerializeField] private ShakingDomino[] _dominoes;
        [Tooltip("옆 도미노가 뒤따라 흔들리기까지의 시간.")]
        [SerializeField, Min(0f)] private float _followSeconds = 0.04f;
        [SerializeField] private QuantityBurstView _burst;
        [SerializeField] private RectTransform _panel;
        [Tooltip("한 번에 올린 개수가 적은 단계부터 차례로.")]
        [SerializeField] private QuantityRaiseTier[] _tiers;
        [SerializeField] private SfxData _rattleSfx;
        [SerializeField] private SfxIntensityData _rattleIntensity;

        private ISfxPlayer _sfxPlayer;
        private Sequence _shaking;
        private Tween _panelShaking;
        private Vector2 _panelRestPosition;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        private void Awake()
        {
            _panelRestPosition = _panel.anchoredPosition;
            foreach (ShakingDomino domino in _dominoes)
            {
                domino.RememberRest();
            }
        }

        private void OnDisable()
        {
            StopShaking();
        }

        public void Play(int previousQuantity, int raisedQuantity)
        {
            QuantityRaiseTier tier = FindTier(raisedQuantity - previousQuantity);
            StopShaking();
            if (tier.CountUpSeconds > 0f)
            {
                _quantityView.CountUp(previousQuantity, raisedQuantity, tier.CountUpSeconds);
            }

            ShakeDominoes(tier);
            ShakePanel(tier.PanelShakePixels);
            _burst.Burst(Mathf.Min(tier.BurstPieceCount, _burst.PieceCapacity), tier.BurstDistance);
        }

        private QuantityRaiseTier FindTier(int addedCount)
        {
            QuantityRaiseTier reachedTier = _tiers[0];
            foreach (QuantityRaiseTier tier in _tiers)
            {
                if (addedCount >= tier.MinAddedCount)
                {
                    reachedTier = tier;
                }
            }

            return reachedTier;
        }

        // 실제로 바뀐 일의 자리(오른쪽)부터 흔들리고, 옆 도미노는 반대로 기울며 뒤따른다.
        private void ShakeDominoes(QuantityRaiseTier tier)
        {
            _shaking = DOTween.Sequence().SetUpdate(true);
            for (int order = 0; order < _dominoes.Length; order++)
            {
                ShakingDomino domino = _dominoes[_dominoes.Length - 1 - order];
                float direction = order % 2 == 0 ? -1f : 1f;
                _shaking.Insert(order * _followSeconds, domino.CreateShake(tier, direction));
            }

            InsertRattle(tier);
        }

        private void InsertRattle(QuantityRaiseTier tier)
        {
            SfxShape shape = _rattleIntensity.ShapeAtIntensity(tier.RattleIntensity);
            var span = new SfxSpan(0f, Mathf.Max(0f, tier.RattleSeconds - RattleFadeSeconds), tier.RattleSeconds);
            for (int rattleIndex = 0; rattleIndex < tier.RattleCount; rattleIndex++)
            {
                _shaking.InsertCallback(rattleIndex * tier.RattleGapSeconds, () => _sfxPlayer.PlaySfx(_rattleSfx, shape, span));
            }
        }

        private void ShakePanel(float pixels)
        {
            if (pixels > 0f)
            {
                _panelShaking = _panel.DOShakeAnchorPos(_shaking.Duration(), pixels, PanelShakeVibrato).SetUpdate(true);
            }
        }

        private void StopShaking()
        {
            _shaking?.Kill();
            _panelShaking?.Kill();
            _panel.anchoredPosition = _panelRestPosition;
            foreach (ShakingDomino domino in _dominoes)
            {
                domino.StandStill();
            }
        }
    }
}
