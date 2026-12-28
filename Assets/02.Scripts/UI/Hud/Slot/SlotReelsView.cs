using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 릴 네 개를 함께 돌리고 왼쪽부터 차례로 세운다. 글자 불빛은 평소 빨갛게 숨 쉬고, 등급이 나오면 그 색으로 켜진다.
    public sealed class SlotReelsView : MonoBehaviour
    {
        private enum LetterLight
        {
            Rest,
            Locked,
            Grade,
        }

        private const float BrightnessSteps = 8f;

        [SerializeField] private SlotReelView[] _reels;
        [SerializeField, Min(0f)] private float _slowestSlotsPerSecond = 13f;
        [SerializeField, Min(0f)] private float _fastestSlotsPerSecond = 26f;

        [Header("차례로 멈춤")]
        [SerializeField, Min(0f)] private float _firstStopSeconds = 0.03f;
        [SerializeField, Min(0f)] private float _stopGapSeconds = 0.07f;
        [SerializeField, Min(0.05f)] private float _stopSeconds = 0.2f;

        [Header("글자 물결")]
        [SerializeField, Min(0f)] private float _waveGapSeconds = 0.05f;
        [SerializeField, Min(0.05f)] private float _hopSeconds = 0.2f;

        [Header("평소 불빛")]
        [SerializeField] private Color _restColor = new Color(1f, 0.14f, 0.22f);
        [SerializeField, Range(0f, 1f)] private float _dimmestGlow = 0.3f;
        [SerializeField, Range(0f, 1f)] private float _brightestGlow = 0.95f;
        [SerializeField, Min(0.1f)] private float _glowPulseSeconds = 1.6f;

        [Header("굴릴 수 없을 때, 등급을 보여 줄 때")]
        [SerializeField] private Color _lockedLetterColor = new Color(0.55f, 0.16f, 0.17f);
        [SerializeField] private Color _lockedPaperColor = new Color(0.62f, 0.58f, 0.6f);
        [Tooltip("릴 종이도 등급 색으로 물들인다. 1이면 글자 뒤 불빛과 같은 밝기다.")]
        [SerializeField, Range(0f, 1f)] private float _gradePaperBrightness = 0.85f;

        private LetterLight _light = LetterLight.Rest;
        private Color _gradeColor;

        public float WaveSeconds
        {
            get { return (_waveGapSeconds * _reels.Length) + _hopSeconds; }
        }

        private void Update()
        {
            switch (_light)
            {
                case LetterLight.Rest:
                    float wave = 0.5f + (0.5f * Mathf.Sin(Time.unscaledTime / _glowPulseSeconds * Mathf.PI * 2f));
                    LightReels(_restColor, Mathf.Round(Mathf.Lerp(_dimmestGlow, _brightestGlow, wave) * BrightnessSteps) / BrightnessSteps, Color.white);
                    break;
                case LetterLight.Locked:
                    LightReels(_lockedLetterColor, 0f, _lockedPaperColor);
                    break;
                case LetterLight.Grade:
                    LightReels(_gradeColor, 1f, DimColor(_gradeColor, _gradePaperBrightness));
                    break;
            }
        }

        public void Spin(float intensity)
        {
            foreach (SlotReelView reel in _reels)
            {
                reel.ShowLoadingWord(false);
                reel.Spin(Mathf.Lerp(_slowestSlotsPerSecond, _fastestSlotsPerSecond, intensity));
            }
        }

        public Sequence CreateStop(TweenCallback<int> onReelStopped)
        {
            Sequence stopping = DOTween.Sequence();
            for (int reelIndex = 0; reelIndex < _reels.Length; reelIndex++)
            {
                int stoppedIndex = reelIndex;
                stopping.InsertCallback(_firstStopSeconds + (_stopGapSeconds * reelIndex), () =>
                {
                    _reels[stoppedIndex].StopOnLetter(_stopSeconds);
                    onReelStopped(stoppedIndex);
                });
            }

            return stopping.AppendInterval(_stopSeconds);
        }

        public Sequence CreateLetterWave(float hopSlots)
        {
            Sequence hopping = DOTween.Sequence();
            for (int reelIndex = 0; reelIndex < _reels.Length; reelIndex++)
            {
                SlotReelView reel = _reels[reelIndex];
                hopping.InsertCallback(_waveGapSeconds * reelIndex, () => reel.Hop(hopSlots, _hopSeconds));
            }

            return hopping.AppendInterval(_hopSeconds);
        }

        public void ShowReady()
        {
            _light = LetterLight.Rest;
            ShowLoadingWord(false);
        }

        public void ShowLocked(bool isLoading)
        {
            _light = LetterLight.Locked;
            ShowLoadingWord(isLoading);
        }

        public void ShowGrade(Color gradeColor)
        {
            _light = LetterLight.Grade;
            _gradeColor = gradeColor;
        }

        private void ShowLoadingWord(bool isLoading)
        {
            foreach (SlotReelView reel in _reels)
            {
                reel.ShowLoadingWord(isLoading);
            }
        }

        private static Color DimColor(Color color, float brightness)
        {
            return new Color(color.r * brightness, color.g * brightness, color.b * brightness, color.a);
        }

        private void LightReels(Color letterColor, float brightness, Color paperColor)
        {
            foreach (SlotReelView reel in _reels)
            {
                reel.Light(letterColor, brightness, paperColor);
            }
        }
    }
}
