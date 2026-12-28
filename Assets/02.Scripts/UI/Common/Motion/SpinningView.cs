using UnityEngine;

namespace Game.UI
{
    // 배경 햇살처럼 쉬지 않고 도는 그림. 배속·일시정지와 무관하다.
    public sealed class SpinningView : MonoBehaviour
    {
        [SerializeField] private float _degreesPerSecond = 20f;

        private void Update()
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Repeat(Time.unscaledTime * _degreesPerSecond, 360f));
        }
    }
}
