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

        [SerializeField] private TooltipPointerView _pointer;
        [SerializeField] private DiceTooltipLookTable _looks;

        public void Show(DiceRow dice, Color diceColor, RectTransform stand)
        {
            PopUp(dice.Name + RarityOpening + dice.Rarity + RarityClosing, dice.Description, diceColor, _looks.FindLook(dice.Rarity));
            _pointer.PointAt(stand);
        }
    }
}
