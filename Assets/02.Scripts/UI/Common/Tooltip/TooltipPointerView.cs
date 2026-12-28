using UnityEngine;

namespace Game.UI
{
    // 말풍선의 꼬리. 가리키는 대상의 가운데로 좌우로만 움직인다.
    public sealed class TooltipPointerView : MonoBehaviour
    {
        public void PointAt(RectTransform target)
        {
            Vector3 localPosition = transform.localPosition;
            localPosition.x = transform.parent.InverseTransformPoint(target.TransformPoint(target.rect.center)).x;
            transform.localPosition = localPosition;
        }
    }
}
