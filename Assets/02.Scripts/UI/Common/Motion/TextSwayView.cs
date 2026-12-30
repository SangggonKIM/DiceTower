using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 글자들이 물 위에 뜬 것처럼 차례로 작게 일렁인다. 읽는 글이라 줄이 흐트러져 보이지 않을 만큼만 움직인다.
    public sealed class TextSwayView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField] private TextCharacterMover _characterMover;
        [Tooltip("위아래로 움직이는 폭(기준 해상도 px).")]
        [SerializeField] private float _height = 3f;
        [Tooltip("좌우로 움직이는 폭(기준 해상도 px).")]
        [SerializeField] private float _width = 1f;
        [SerializeField] private float _swaySeconds = 1.8f;
        [Tooltip("물결 하나의 가로 길이(기준 해상도 px).")]
        [SerializeField] private float _waveLength = 340f;
        [Tooltip("켜면 배속과 히트스톱에 상관없이 같은 빠르기로 일렁인다.")]
        [SerializeField] private bool _ignoresTimeScale;

        private Tween _swaying;
        private float _passedWaves;

        // 글자가 제자리를 지나 위로 솟는 순간에 글자 순번으로 알린다.
        public event Action<int> OnCharacterRising;

        private void OnEnable()
        {
            _passedWaves = 0f;
            _swaying = _characterMover.MoveRepeatedly(_swaySeconds, SwayAt).SetUpdate(_ignoresTimeScale);
        }

        private void OnDisable()
        {
            _swaying.Kill();
        }

        private void LateUpdate()
        {
            float previousWaves = _passedWaves;
            _passedWaves = _swaying.Elapsed() / _swaySeconds;
            if (OnCharacterRising == null)
            {
                return;
            }

            TMP_TextInfo textInfo = _text.textInfo;
            for (int characterIndex = 0; characterIndex < textInfo.characterCount; characterIndex++)
            {
                if (textInfo.characterInfo[characterIndex].isVisible
                    && CountRises(characterIndex, _passedWaves) > CountRises(characterIndex, previousWaves))
                {
                    OnCharacterRising.Invoke(characterIndex);
                }
            }
        }

        private int CountRises(int characterIndex, float passedWaves)
        {
            return Mathf.FloorToInt(passedWaves - WaveDelayOf(characterIndex));
        }

        private float WaveDelayOf(int characterIndex)
        {
            // 글자 순번으로 늦추면 줄마다 박자가 달라 위아래 줄이 서로 부딪친다. 가로 위치로 늦춰 여러 줄이 함께 움직이게 한다.
            return _text.textInfo.characterInfo[characterIndex].origin / _waveLength;
        }

        private Vector2 SwayAt(int characterIndex, float progress)
        {
            float angle = (progress - WaveDelayOf(characterIndex)) * Mathf.PI * 2f;
            return new Vector2(Mathf.Cos(angle) * _width, Mathf.Sin(angle) * _height);
        }
    }
}
