using System;
using System.Collections.Generic;
using Game.Outgame.Shop;
using UnityEngine;

namespace Game.UI
{
    // 수량 버튼에 마우스를 올리면 얼마씩 바뀌는지 보인다. 구매 패널과 승급 패널이 말풍선 하나를 같이 쓴다.
    public sealed class QuantityTooltipPresenter : MonoBehaviour
    {
        [SerializeField] private HoverArea _decreaseArea;
        [SerializeField] private HoverArea _increaseArea;
        [SerializeField] private HoverArea _resetArea;
        [SerializeField] private HoverArea _addTenArea;
        [SerializeField] private HoverArea _maxArea;
        [SerializeField] private PointedTooltipView _tooltip;
        [SerializeField] private Color _lightColor = Color.yellow;
        [Tooltip("설명에 들어갈 행동. 예: 구매, 승급")]
        [SerializeField] private string _purchaseWord = "구매";

        private readonly List<(HoverArea Area, Action PopUp)> _hoverReactions = new List<(HoverArea Area, Action PopUp)>();

        private void Awake()
        {
            AddReaction(_decreaseArea, $"-{DiceShopView.QuantityStep}개", $"{_purchaseWord} 수량을 {DiceShopView.QuantityStep}개씩 줄인다");
            AddReaction(_increaseArea, $"+{DiceShopView.QuantityStep}개", $"{_purchaseWord} 수량을 {DiceShopView.QuantityStep}개씩 늘린다");
            AddReaction(_resetArea, "RESET", $"{_purchaseWord} 수량을 {DiceShopView.InitialQuantity}개로 되돌린다");
            AddReaction(_addTenArea, $"+{DiceShopView.LargeQuantityStep}개", $"{_purchaseWord} 수량을 {DiceShopView.LargeQuantityStep}개씩 늘린다");
            AddReaction(_maxArea, "MAX", $"지금 골드로 가능한 만큼 고른다\n한 번에 {ShopQuantitySelection.MaxQuantity}개까지");
        }

        private void OnEnable()
        {
            foreach ((HoverArea area, Action popUp) in _hoverReactions)
            {
                area.OnHoverChanged += popUp;
            }
        }

        private void OnDisable()
        {
            foreach ((HoverArea area, Action popUp) in _hoverReactions)
            {
                area.OnHoverChanged -= popUp;
            }

            _tooltip.Hide();
        }

        private void AddReaction(HoverArea area, string shownName, string description)
        {
            _hoverReactions.Add((area, () => ShowOrHide(area, shownName, description)));
        }

        private void ShowOrHide(HoverArea area, string shownName, string description)
        {
            if (area.IsHovered)
            {
                _tooltip.Show(shownName, description, _lightColor, area.Rect);
            }
            else
            {
                _tooltip.Hide();
            }
        }
    }
}
