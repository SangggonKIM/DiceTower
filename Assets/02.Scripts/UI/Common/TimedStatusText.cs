using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 잠깐 보였다가 저절로 사라지는 안내 문구. 숨어 있을 때는 오브젝트를 꺼 둔다.
    public sealed class TimedStatusText : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private float _visibleSeconds = 4f;
        [Tooltip("비워 두면 튀지 않고 바로 보인다.")]
        [SerializeField] private TextPopMotion _popMotion;

        private float _hideTime;

        public void Show(string message)
        {
            _text.text = message;
            _hideTime = Time.unscaledTime + _visibleSeconds;
            gameObject.SetActive(true);
            if (_popMotion != null)
            {
                _popMotion.Play();
            }
        }

        public void Show(string message, Color color)
        {
            _text.color = color;
            Show(message);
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
