using UnityEngine;

namespace Game.UI
{
    // 희귀도가 없는 말풍선(강화, 마일스톤, 술잔)이 함께 쓰는 글자 연출.
    [CreateAssetMenu(fileName = "tooltip_look", menuName = "DiceTower/Feel/Tooltip Look")]
    public sealed class TooltipLookData : ScriptableObject
    {
        [SerializeField] private TooltipLook _look = new TooltipLook();

        public TooltipLook Look
        {
            get { return _look; }
        }
    }
}
