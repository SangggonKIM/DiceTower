using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 볼륨 손잡이인 포커칩. 막대 위를 미끄러지지 않고 굴러가며, 값이 바뀌면 숫자판이 튄다. 음소거하면 불이 꺼진다.
    public sealed class VolumeChipView : MonoBehaviour
    {
        [SerializeField] private RectTransform _chip;
        [SerializeField] private Graphic[] _lights;
        [SerializeField] private RectTransform _readout;
        [Tooltip("볼륨 0에서 100까지 칩이 움직이는 거리.")]
        [SerializeField, Min(1f)] private float _railLength = 400f;
        [SerializeField] private Color _mutedColor = new Color(0.35f, 0.3f, 0.4f);
        [SerializeField, Min(1f)] private float _readoutPeakScale = 1.18f;
        [SerializeField, Min(0.01f)] private float _readoutSeconds = 0.18f;

        private Sequence _popping;

        public void RollTo(float volume)
        {
            float radius = _chip.rect.width * 0.5f;
            _chip.localRotation = Quaternion.Euler(0f, 0f, -volume * _railLength / radius * Mathf.Rad2Deg);
        }

        public void PopReadout()
        {
            _popping?.Kill();
            _popping = ScalePulse.Play(_readout, 1f, _readoutPeakScale, _readoutSeconds).SetUpdate(true);
        }

        public void SetMuted(bool isMuted)
        {
            foreach (Graphic light in _lights)
            {
                light.color = isMuted ? _mutedColor : Color.white;
            }
        }

        private void OnDisable()
        {
            _popping?.Kill();
            _readout.localScale = Vector3.one;
        }
    }
}
