using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    public sealed class LevelBoardView : MonoBehaviour
    {
        private const string MaxLevelPrefix = "/";
        private const string RaisePrefix = "+";
        private const char LeadingDigit = '0';

        [Tooltip("왼쪽(큰 자리)부터 차례로.")]
        [SerializeField] private LevelCardView[] _cards;
        [SerializeField] private TMP_Text _maxLevelText;
        [SerializeField] private Color _maxLevelColor = Color.gray;
        [SerializeField] private Color _raiseColor = Color.green;
        [SerializeField, Min(0.01f)] private float _turnSeconds = 0.16f;

        private Sequence _turning;

        public int ShownLevel { get; private set; }

        public void ShowMaxLevel(int maxLevel)
        {
            _maxLevelText.text = MaxLevelPrefix + maxLevel;
            _maxLevelText.color = _maxLevelColor;
        }

        // 최대 레벨 자리에 한 번에 오를 레벨 수를 미리 보여 준다. ShowMaxLevel로 되돌린다.
        public void PreviewRaise(int levelCount)
        {
            _maxLevelText.text = RaisePrefix + levelCount;
            _maxLevelText.color = _raiseColor;
        }

        public void ShowLevel(int level)
        {
            _turning?.Kill();
            ShownLevel = level;
            string digits = DigitsOf(level);
            for (int cardOrder = 0; cardOrder < _cards.Length; cardOrder++)
            {
                _cards[cardOrder].ShowDigit(digits[cardOrder].ToString());
            }
        }

        public void TurnTo(int level)
        {
            string previousDigits = DigitsOf(ShownLevel);
            ShowLevel(ShownLevel);
            ShownLevel = level;
            string digits = DigitsOf(level);
            _turning = DOTween.Sequence().SetUpdate(true);
            for (int cardOrder = 0; cardOrder < _cards.Length; cardOrder++)
            {
                if (digits[cardOrder] != previousDigits[cardOrder])
                {
                    _turning.Join(_cards[cardOrder].CreateTurn(digits[cardOrder].ToString(), _turnSeconds));
                }
            }
        }

        private string DigitsOf(int level)
        {
            return level.ToString().PadLeft(_cards.Length, LeadingDigit);
        }
    }
}
