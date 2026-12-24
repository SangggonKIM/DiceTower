using System.Text;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 바뀐 숫자가 슬롯머신 릴처럼 돌다가 왼쪽 자리부터 차례로 멈춘다. 멈춰 있을 때는 글자 하나로 된 _text만 보인다.
    public sealed class ReelNumberView : MonoBehaviour
    {
        private const int DigitCount = 10;

        [SerializeField] private TMP_Text _text;
        [Tooltip("도는 동안 자리마다 하나씩 쓰는 세로 줄. 글자 수가 이보다 많으면 돌지 않고 바로 바뀐다.")]
        [SerializeField] private TMP_Text[] _reels;
        [Tooltip("새 숫자에 멈추기 전에 스쳐 지나가는 숫자 개수.")]
        [SerializeField, Min(1)] private int _passingDigitCount = 4;
        [Tooltip("첫 자리가 멈추는 때(전체 시간에 대한 비율).")]
        [SerializeField, Range(0.1f, 1f)] private float _firstStopRatio = 0.55f;

        private readonly StringBuilder _reelLines = new StringBuilder();
        private Sequence _rolling;

        public string ShownText
        {
            get { return _text.text; }
        }

        public void ChangeColor(Color color)
        {
            _text.color = color;
            foreach (TMP_Text reel in _reels)
            {
                reel.color = color;
            }
        }

        public void Show(string number)
        {
            _rolling?.Kill();
            HideReels();
            _text.enabled = true;
            _text.text = number;
        }

        public void Roll(string previousNumber, string number, float seconds)
        {
            Show(number);
            if (number.Length == 0 || number.Length > _reels.Length || !isActiveAndEnabled)
            {
                return;
            }

            _text.ForceMeshUpdate();
            _rolling = DOTween.Sequence().SetUpdate(true).OnKill(HideReels);
            for (int order = 0; order < number.Length; order++)
            {
                float stopRatio = number.Length == 1 ? 1f : Mathf.Lerp(_firstStopRatio, 1f, order / (number.Length - 1f));
                TMP_CharacterInfo character = _text.textInfo.characterInfo[order];
                int previousOrder = previousNumber.Length - number.Length + order;
                char previousCharacter = previousOrder >= 0 ? previousNumber[previousOrder] : ' ';
                _rolling.Insert(0f, CreateReelSpin(_reels[order], character, previousCharacter, seconds * stopRatio));
            }

            _text.enabled = false;
            _rolling.AppendCallback(() => _text.enabled = true);
        }

        private void OnDisable()
        {
            _rolling?.Kill();
            _text.enabled = true;
        }

        private Tween CreateReelSpin(TMP_Text reel, TMP_CharacterInfo target, char previousCharacter, float seconds)
        {
            _reelLines.Clear();
            _reelLines.Append(previousCharacter);
            int firstDigit = Random.Range(0, DigitCount);
            for (int passing = 0; passing < _passingDigitCount; passing++)
            {
                _reelLines.Append('\n').Append((firstDigit + passing) % DigitCount);
            }

            _reelLines.Append('\n').Append(target.character);
            reel.gameObject.SetActive(true);
            reel.text = _reelLines.ToString();
            reel.ForceMeshUpdate();

            RectTransform reelRect = reel.rectTransform;
            TMP_LineInfo[] lines = reel.textInfo.lineInfo;
            float restHeight = _text.rectTransform.localPosition.y + target.baseLine - lines[0].baseline;
            float travel = lines[0].baseline - lines[_passingDigitCount + 1].baseline;
            float left = _text.rectTransform.localPosition.x + target.origin - reel.textInfo.characterInfo[0].origin;
            reelRect.localPosition = new Vector3(left, restHeight, 0f);
            return ValueTween.Create(0f, travel, seconds, height => reelRect.localPosition = new Vector3(left, restHeight + height, 0f))
                .SetEase(Ease.OutCubic);
        }

        private void HideReels()
        {
            foreach (TMP_Text reel in _reels)
            {
                reel.gameObject.SetActive(false);
            }
        }
    }
}
