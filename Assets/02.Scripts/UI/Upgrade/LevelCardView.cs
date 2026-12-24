using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 레벨 점수판의 숫자 한 자리. 앞장이 위쪽을 축으로 접혀 올라가면 뒤에 있던 새 숫자가 드러난다.
    public sealed class LevelCardView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _restingDigit;
        [Tooltip("넘어가는 앞장. 피벗이 위쪽 가운데여야 한다.")]
        [SerializeField] private RectTransform _turningCard;
        [SerializeField] private TMP_Text _turningDigit;

        private string _shownDigit = string.Empty;

        public void ShowDigit(string digit)
        {
            _shownDigit = digit;
            _restingDigit.text = digit;
            _turningCard.gameObject.SetActive(false);
        }

        public Tween CreateTurn(string digit, float seconds)
        {
            _turningDigit.text = _shownDigit;
            ShowDigit(digit);
            _turningCard.gameObject.SetActive(true);
            SetTurningHeight(1f);
            return ValueTween.Create(1f, 0f, seconds, SetTurningHeight)
                .SetEase(Ease.InQuad)
                .OnKill(() => _turningCard.gameObject.SetActive(false));
        }

        private void SetTurningHeight(float height)
        {
            _turningCard.localScale = new Vector3(1f, height, 1f);
        }
    }
}
