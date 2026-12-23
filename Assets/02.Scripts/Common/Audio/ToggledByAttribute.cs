using UnityEngine;

namespace Game.Common
{
    // 같은 오브젝트의 bool 필드가 꺼져 있으면 인스펙터에서 이 필드를 비활성화한다(ToggledByDrawer).
    public sealed class ToggledByAttribute : PropertyAttribute
    {
        public ToggledByAttribute(string toggleFieldName)
        {
            ToggleFieldName = toggleFieldName;
        }

        public string ToggleFieldName { get; }
    }
}
