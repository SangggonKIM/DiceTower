using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 로그인 창 전체가 함께 움직이는 순간: 로그인을 누르면 글자가 위에서 아래로 물결치고, 실패하면 고개를 젓듯 흔들린다.
    public sealed class LoginFormMotionView : MonoBehaviour
    {
        [Serializable]
        private sealed class WaveSettings
        {
            public float Height = 7f;
            public float CharacterSeconds = 0.4f;
            [Tooltip("한 줄의 첫 글자부터 마지막 글자까지 물결이 지나가는 시간.")]
            public float TravelSeconds = 0.3f;
            [Tooltip("아래 줄이 윗줄보다 늦게 시작하는 시간.")]
            public float RowDelaySeconds = 0.07f;
        }

        [Serializable]
        private sealed class ShakeSettings
        {
            public float Seconds = 0.6f;
            public float RowWidth = 15f;
            public float TextWidth = 12f;
            public float Swings = 4f;
            [Tooltip("글자마다 어긋나는 정도(흔들림 한 번 대비).")]
            public float CharacterLag = 0.06f;
            public float MessagePopScale = 0.35f;
            public int MessageBlinks = 3;
            public Color MessageColor = new Color(1f, 0.54f, 0.5f);
        }

        [Tooltip("위에서 아래 순서.")]
        [SerializeField] private TextCharacterMover[] _texts;
        [SerializeField] private RectTransform[] _inputRows;
        [SerializeField] private TextCharacterMover _buttonLabel;
        [SerializeField] private TMP_Text _message;
        [SerializeField] private WaveSettings _wave;
        [SerializeField] private ShakeSettings _shake;

        private Vector2[] _rowRestPositions;
        private Color _messageRestColor;
        private Tween _shaking;

        private void Awake()
        {
            _rowRestPositions = Array.ConvertAll(_inputRows, row => row.anchoredPosition);
            _messageRestColor = _message.color;
        }

        private void OnDisable()
        {
            _shaking?.Kill();
            ShakeForm(1f);
        }

        public void PlaySubmitWave()
        {
            for (int rowIndex = 0; rowIndex < _texts.Length; rowIndex++)
            {
                WaveText(_texts[rowIndex], rowIndex * _wave.RowDelaySeconds);
            }
        }

        public void PlayFailureShake()
        {
            _shaking?.Kill();
            _shaking = ValueTween.Create(0f, 1f, _shake.Seconds, ShakeForm);
            _buttonLabel.Move(_shake.Seconds, (characterIndex, progress) => Vector2.right * SwingAt(progress, characterIndex * _shake.CharacterLag, _shake.TextWidth));
        }

        private void WaveText(TextCharacterMover text, float startSeconds)
        {
            float totalSeconds = startSeconds + _wave.TravelSeconds + _wave.CharacterSeconds;
            float characterInterval = _wave.TravelSeconds / Mathf.Max(1, text.CountCharacters());
            text.Move(totalSeconds, (characterIndex, progress) =>
            {
                float elapsed = progress * totalSeconds - startSeconds - characterIndex * characterInterval;
                float ownProgress = Mathf.Clamp01(elapsed / _wave.CharacterSeconds);
                return Vector2.up * (Mathf.Sin(ownProgress * Mathf.PI * 2f) * (1f - ownProgress) * _wave.Height);
            });
        }

        private void ShakeForm(float progress)
        {
            for (int rowIndex = 0; rowIndex < _inputRows.Length; rowIndex++)
            {
                _inputRows[rowIndex].anchoredPosition = PixelGrid.Snap(_rowRestPositions[rowIndex] + Vector2.right * SwingAt(progress, 0f, _shake.RowWidth));
            }

            float remaining = 1f - progress;
            bool isBlinkOn = progress < 1f && Mathf.Repeat(progress * _shake.MessageBlinks, 1f) < 0.6f;
            _message.color = isBlinkOn ? _shake.MessageColor : _messageRestColor;
            _message.rectTransform.localScale = Vector3.one * (1f + _shake.MessagePopScale * remaining * remaining * remaining);
        }

        private float SwingAt(float progress, float lag, float width)
        {
            float remaining = 1f - progress;
            return Mathf.Sin((progress * _shake.Swings - lag * remaining) * Mathf.PI * 2f) * remaining * remaining * width;
        }
    }
}
