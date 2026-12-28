using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 이름과 설명을 보이는 말풍선. 나타날 때 튕기고 글자가 튀며, 떠 있는 동안 글자가 일렁인다.
    // 어디에 뜨고 얼마나 세게 움직이는지는 구체 말풍선이 정한다.
    public abstract class NamedTooltipView : MonoBehaviour
    {
        private const string WordOpening = "<nobr>";
        private const string WordClosing = "</nobr>";
        private const int TiltVibrato = 6;
        private const float TiltElasticity = 0.7f;
        private const float DescriptionHopRatio = 0.4f;
        private const float HopSecondsRatio = 1.6f;

        [SerializeField] private RectTransform _root;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private WavingTextView _nameWave;
        [SerializeField] private WavingTextView _descriptionWave;

        private Sequence _popping;

        protected RectTransform Root
        {
            get { return _root; }
        }

        public void Hide()
        {
            StopPopping();
            _root.gameObject.SetActive(false);
        }

        // 떠 있는 동안 값만 바뀔 때 쓴다. 연출은 다시 하지 않는다.
        public void ReplaceText(string shownName, string description)
        {
            _nameText.text = shownName;
            _descriptionText.text = KeepWordsWhole(description);
        }

        // lightColor: 이름 글자와 글자 빛의 색. 설명 글자 면의 색은 재질이 정한다.
        protected void PopUp(string shownName, string description, Color lightColor, TooltipLook look)
        {
            StopPopping();
            _nameText.fontSharedMaterial = look.NameMaterial;
            _descriptionText.fontSharedMaterial = look.DescriptionMaterial;
            _nameText.color = lightColor;
            _descriptionText.color = lightColor;
            ReplaceText(shownName, description);
            _root.gameObject.SetActive(true);
            PlayMotion(look);
        }

        // TMP는 한글을 글자 사이에서도 줄을 바꿔서, 단어마다 묶어 띄어쓰기에서만 바뀌게 한다.
        private static string KeepWordsWhole(string text)
        {
            return WordOpening + text.Replace(" ", WordClosing + " " + WordOpening) + WordClosing;
        }

        private void PlayMotion(TooltipLook look)
        {
            float hopSeconds = look.PopSeconds * HopSecondsRatio;
            _nameWave.Play(look.HopHeight, hopSeconds, look.NameWaveHeight, look.WaveSeconds);
            _descriptionWave.Play(look.HopHeight * DescriptionHopRatio, hopSeconds, look.DescriptionWaveHeight, look.WaveSeconds);
            _popping = DOTween.Sequence()
                .SetUpdate(true)
                .Join(ScalePulse.PlayBounce(_root, 1f, look.PopScale, look.PopSeconds))
                .Join(_root.DOPunchRotation(new Vector3(0f, 0f, look.TiltDegrees), look.PopSeconds, TiltVibrato, TiltElasticity));
        }

        private void StopPopping()
        {
            _popping?.Kill();
            _root.localScale = Vector3.one;
            _root.localRotation = Quaternion.identity;
        }
    }
}
