using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 칸 테두리의 네온. 마우스가 닿아 있으면 켜져 있고, 강화하면 불빛이 한 바퀴 돈다.
    public sealed class UpgradeRowNeonView : MonoBehaviour
    {
        [SerializeField] private Graphic _hoverNeon;
        [Tooltip("Filled Radial 360 그림. 채우며 돌고, 같은 방향으로 꼬리를 지운다.")]
        [SerializeField] private Image _lapNeon;
        [SerializeField, Min(0.01f)] private float _lapHeadSeconds = 0.17f;
        [SerializeField, Min(0.01f)] private float _lapTailSeconds = 0.1f;
        [Header("반짝이")]
        [SerializeField] private Graphic[] _sparkles;
        [SerializeField, Min(0.05f)] private float _sparkleSeconds = 0.25f;

        private bool _isLit;
        private Sequence _lapping;

        public void ShowLit(bool isLit)
        {
            _isLit = isLit;
            _hoverNeon.enabled = isLit;
            ShowSparkles();
        }

        public void PlayLap()
        {
            _lapping?.Kill();
            _lapNeon.enabled = true;
            _lapNeon.fillClockwise = true;
            _lapNeon.fillAmount = 0f;
            _lapping = DOTween.Sequence().SetUpdate(true)
                .Append(ValueTween.Create(0f, 1f, _lapHeadSeconds, FillLap))
                .AppendCallback(() => _lapNeon.fillClockwise = false)
                .Append(ValueTween.Create(1f, 0f, _lapTailSeconds, FillLap))
                .OnKill(() => _lapNeon.enabled = false);
        }

        public void ReturnToRest()
        {
            _lapping?.Kill();
            _lapNeon.enabled = false;
            ShowLit(false);
        }

        private void Update()
        {
            if (_isLit)
            {
                ShowSparkles();
            }
        }

        private void ShowSparkles()
        {
            int beat = Mathf.FloorToInt(Time.unscaledTime / _sparkleSeconds);
            for (int sparkleIndex = 0; sparkleIndex < _sparkles.Length; sparkleIndex++)
            {
                _sparkles[sparkleIndex].enabled = _isLit && (beat + sparkleIndex) % 2 == 0;
            }
        }

        private void FillLap(float amount)
        {
            _lapNeon.fillAmount = amount;
        }
    }
}
