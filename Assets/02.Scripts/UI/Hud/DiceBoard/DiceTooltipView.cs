using DG.Tweening;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 마우스를 올린 전시대의 주사위 이름, 희귀도, 능력. 전시대 줄 바로 아래에 뜨고 꼬리가 그 전시대를 가리킨다.
    // 희귀할수록 글자 빛과 움직임이 강해진다.
    public sealed class DiceTooltipView : NamedTooltipView
    {
        private const string RarityOpening = "  <size=80%>";
        private const string RarityClosing = "</size>";
        private const int TiltVibrato = 6;
        private const float TiltElasticity = 0.7f;
        private const float DescriptionHopRatio = 0.4f;
        private const float HopSecondsRatio = 1.6f;

        [Tooltip("전시대를 가리키는 꼬리.")]
        [SerializeField] private RectTransform _pointer;
        [SerializeField] private DiceTooltipLookTable _looks;
        [SerializeField] private WavingTextView _nameWave;
        [SerializeField] private WavingTextView _descriptionWave;

        private Sequence _popping;

        public void Show(DiceRow dice, Color diceColor, RectTransform stand)
        {
            StopPopping();
            DiceTooltipLook look = _looks.FindLook(dice.Rarity);
            NameText.fontSharedMaterial = look.NameMaterial;
            DescriptionText.fontSharedMaterial = look.DescriptionMaterial;
            NameText.color = diceColor;
            DescriptionText.color = diceColor;
            ShowText(dice.Name + RarityOpening + dice.Rarity + RarityClosing, dice.Description);
            PointAt(stand);
            PlayMotion(look);
        }

        public override void Hide()
        {
            StopPopping();
            base.Hide();
        }

        private void PointAt(RectTransform stand)
        {
            Vector3 pointerPosition = _pointer.localPosition;
            pointerPosition.x = _pointer.parent.InverseTransformPoint(stand.TransformPoint(stand.rect.center)).x;
            _pointer.localPosition = pointerPosition;
        }

        private void PlayMotion(DiceTooltipLook look)
        {
            float hopSeconds = look.PopSeconds * HopSecondsRatio;
            _nameWave.Play(look.HopHeight, hopSeconds, look.NameWaveHeight, look.WaveSeconds);
            _descriptionWave.Play(look.HopHeight * DescriptionHopRatio, hopSeconds, look.DescriptionWaveHeight, look.WaveSeconds);
            _popping = DOTween.Sequence()
                .SetUpdate(true)
                .Join(ScalePulse.PlayBounce(Root, 1f, look.PopScale, look.PopSeconds))
                .Join(Root.DOPunchRotation(new Vector3(0f, 0f, look.TiltDegrees), look.PopSeconds, TiltVibrato, TiltElasticity));
        }

        private void StopPopping()
        {
            _popping?.Kill();
            Root.localScale = Vector3.one;
            Root.localRotation = Quaternion.identity;
        }
    }
}
