using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 상자에서 솟는 빛줄기 하나와 그 안을 타고 오르는 아이템 릴. 거리는 상자 입구가 0, 멈출 자리가 1이다.
    public sealed class LootReelView : MonoBehaviour
    {
        private const float StopDistance = 1f;

        [SerializeField] private Image _beam;
        [SerializeField] private Image[] _icons;
        [SerializeField, Range(0.2f, 1f)] private float _iconSpacing = 0.45f;
        [Tooltip("멈출 아이템이 나오기 전에 릴 전체가 도는 바퀴 수.")]
        [SerializeField, Min(1)] private int _lapCount = 3;
        [SerializeField, Range(0f, 1f)] private float _mouthScale = 0.35f;
        [Tooltip("멈출 자리보다 빛줄기가 더 뻗는 비율.")]
        [SerializeField, Min(1f)] private float _beamReach = 2.4f;
        [SerializeField, Range(0f, 1f)] private float _restingBeamAlpha = 0.45f;

        private readonly List<int> _shownLaps = new List<int>();
        private IReadOnlyList<Sprite> _passingIcons;
        private Sprite _stopIcon;
        private Vector2 _stopOffset;

        private float LapDistance
        {
            get { return _iconSpacing * _icons.Length; }
        }

        private float TravelDistance
        {
            get { return (LapDistance * _lapCount) + StopDistance; }
        }

        public void Prepare(Vector2 mouth, Vector2 stop, IReadOnlyList<Sprite> passingIcons, Sprite stopIcon)
        {
            _passingIcons = passingIcons;
            _stopIcon = stopIcon;
            _stopOffset = stop - mouth;
            ((RectTransform)transform).anchoredPosition = mouth;

            RectTransform beamRect = _beam.rectTransform;
            beamRect.localRotation = Quaternion.FromToRotation(Vector3.up, _stopOffset);
            beamRect.sizeDelta = new Vector2(beamRect.sizeDelta.x, _stopOffset.magnitude * _beamReach);
            ShowBeam(0f, 1f);
            HideIcons();
        }

        public Tween CreateBeamRiseTween(float seconds)
        {
            return ValueTween.Create(0f, 1f, seconds, height => ShowBeam(height, 1f)).SetEase(Ease.OutQuad);
        }

        // onIconPassed: 멈출 자리를 아이템이 지날 때마다 릴의 진행도(0~1)를 알린다.
        public Tween CreateSpinTween(float seconds, Action<float> onIconPassed)
        {
            int passedCount = 0;
            return ValueTween.Create(0f, TravelDistance, seconds, travelled =>
            {
                PlaceIcons(travelled);
                int nowPassed = Mathf.FloorToInt(Mathf.Max(0f, travelled - StopDistance) / _iconSpacing);
                if (nowPassed > passedCount)
                {
                    passedCount = nowPassed;
                    onIconPassed?.Invoke(travelled / TravelDistance);
                }
            }).SetEase(Ease.OutCubic);
        }

        // 멈춘 아이템은 카드가 이어받으므로 릴은 비우고 빛줄기만 옅게 남긴다.
        public void Rest()
        {
            HideIcons();
            ShowBeam(1f, _restingBeamAlpha);
        }

        public void Hide()
        {
            HideIcons();
            _beam.enabled = false;
        }

        private void ShowBeam(float height, float alpha)
        {
            _beam.enabled = height > 0f;
            _beam.rectTransform.localScale = new Vector3(1f, height, 1f);
            Color color = _beam.color;
            color.a = alpha;
            _beam.color = color;
        }

        private void PlaceIcons(float travelled)
        {
            for (int iconIndex = 0; iconIndex < _icons.Length; iconIndex++)
            {
                float climbed = travelled - (_iconSpacing * iconIndex);
                Image icon = _icons[iconIndex];
                icon.enabled = climbed > 0f;
                if (climbed <= 0f)
                {
                    continue;
                }

                int lap = Mathf.FloorToInt(climbed / LapDistance);
                if (lap != _shownLaps[iconIndex])
                {
                    _shownLaps[iconIndex] = lap;
                    icon.sprite = PickIcon(iconIndex, lap);
                }

                float distance = climbed - (lap * LapDistance);
                icon.rectTransform.anchoredPosition = _stopOffset * distance;
                icon.rectTransform.localScale = Vector3.one * Mathf.LerpUnclamped(_mouthScale, 1f, distance);
            }
        }

        private Sprite PickIcon(int iconIndex, int lap)
        {
            bool isStopIcon = iconIndex == 0 && lap == _lapCount && _stopIcon != null;
            return isStopIcon ? _stopIcon : _passingIcons[UnityEngine.Random.Range(0, _passingIcons.Count)];
        }

        private void HideIcons()
        {
            _shownLaps.Clear();
            foreach (Image icon in _icons)
            {
                icon.enabled = false;
                _shownLaps.Add(-1);
            }
        }
    }
}
