using UnityEngine;

namespace Game.UI
{
    // 마우스를 올린 강화의 전체 설명. 칸의 높이를 따라가되, 위쪽 간판을 가리지 않을 만큼만 올라간다.
    public sealed class UpgradeTooltipView : NamedTooltipView
    {
        [Tooltip("말풍선 가운데가 올라갈 수 있는 가장 높은 곳(부모 기준 y).")]
        [SerializeField] private float _highestY = 300f;
        [SerializeField] private TooltipLookData _look;
        [SerializeField] private Color _lightColor = Color.white;

        public void Show(string upgradeName, string description, Transform row)
        {
            Vector3 localPosition = Root.localPosition;
            localPosition.y = Mathf.Round(Mathf.Min(_highestY, Root.parent.InverseTransformPoint(row.position).y));
            Root.localPosition = localPosition;
            PopUp(upgradeName, description, _lightColor, _look.Look);
        }
    }
}
