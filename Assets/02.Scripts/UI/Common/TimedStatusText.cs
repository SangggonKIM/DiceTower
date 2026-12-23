using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 잠깐 보였다가 저절로 사라지는 안내 문구. 숨어 있을 때는 오브젝트를 꺼 둔다.
    public sealed class TimedStatusText : MonoBehaviour
    {
        private const float DefaultVisibleSeconds = 4f;

        [SerializeField] private TMP_Text _text;

        private float _hideTime;

        public void Show(string message)
        {
            _text.text = message;
            _hideTime = Time.unscaledTime + DefaultVisibleSeconds;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (Time.unscaledTime >= _hideTime)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
