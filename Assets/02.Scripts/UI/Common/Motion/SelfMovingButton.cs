using UnityEngine;

namespace Game.UI
{
    // 실행 중에 만들어 ButtonMotionPresenter의 인스펙터 목록에 넣을 수 없는, 자기 연출이 따로 있는 버튼에 붙인다.
    [DisallowMultipleComponent]
    public sealed class SelfMovingButton : MonoBehaviour
    {
    }
}
