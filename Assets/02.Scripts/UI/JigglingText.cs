using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 발라트로 점수처럼 글자마다 시차를 두고 튀었다가 가라앉는다. 글자 전체의 크기와 기울기는 쓰는 쪽이 따로 움직인다.
    public sealed class JigglingText : MonoBehaviour
    {
        private const float HopCount = 2f;
        private const float TiltSwingCount = 3f;
        private const int CornersPerCharacter = 4;

        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0.05f)] private float _seconds = 0.45f;
        [Tooltip("첫 글자와 마지막 글자가 출발하는 시차. 전체 시간에 대한 비율이다.")]
        [SerializeField, Range(0f, 0.8f)] private float _lastCharacterDelay = 0.35f;
        [Header("가장 세게 튈 때")]
        [SerializeField, Min(0f)] private float _hopHeight = 12f;
        [SerializeField, Min(0f)] private float _tiltDegrees = 16f;
        [SerializeField, Min(0f)] private float _swellRatio = 0.3f;

        private float _strength;
        private float _progress;
        private bool _isJiggling;
        private Tween _progressTween;

        // strength: 0이면 움직이지 않고, 1이면 가장 세게 튄다.
        public void Jiggle(float strength)
        {
            _progressTween?.Kill();
            _strength = strength;
            _progress = 0f;
            _isJiggling = true;
            _progressTween = DOTween.To(() => _progress, progress => _progress = progress, 1f, _seconds).SetEase(Ease.Linear);
        }

        // TMP가 이번 프레임의 글자를 다 만든 뒤에 정점을 옮겨야 해서, 숫자를 바꾸는 트윈(Update)보다 늦게 돈다.
        private void LateUpdate()
        {
            if (!_isJiggling)
            {
                return;
            }

            _text.ForceMeshUpdate();
            _isJiggling = _progress < 1f;
            if (_isJiggling)
            {
                MoveCharacters(_text.textInfo);
                _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
            }
        }

        private void MoveCharacters(TMP_TextInfo textInfo)
        {
            for (int characterIndex = 0; characterIndex < textInfo.characterCount; characterIndex++)
            {
                TMP_CharacterInfo character = textInfo.characterInfo[characterIndex];
                if (character.isVisible)
                {
                    float delay = _lastCharacterDelay * characterIndex / textInfo.characterCount;
                    float characterProgress = Mathf.Clamp01((_progress - delay) / (1f - _lastCharacterDelay));
                    float tiltDirection = characterIndex % 2 == 0 ? 1f : -1f;
                    MoveCharacter(textInfo.meshInfo[character.materialReferenceIndex].vertices, character.vertexIndex, characterProgress, tiltDirection);
                }
            }
        }

        private void MoveCharacter(Vector3[] vertices, int firstVertex, float characterProgress, float tiltDirection)
        {
            float leftStrength = _strength * (1f - characterProgress);
            float hop = Mathf.Abs(Mathf.Sin(characterProgress * Mathf.PI * HopCount)) * leftStrength * _hopHeight;
            float tilt = Mathf.Sin(characterProgress * Mathf.PI * TiltSwingCount) * leftStrength * _tiltDegrees * tiltDirection;
            float scale = 1f + (Mathf.Sin(characterProgress * Mathf.PI) * leftStrength * _swellRatio);
            Vector3 center = (vertices[firstVertex] + vertices[firstVertex + 2]) * 0.5f;
            Quaternion rotation = Quaternion.Euler(0f, 0f, tilt);
            for (int corner = firstVertex; corner < firstVertex + CornersPerCharacter; corner++)
            {
                vertices[corner] = center + (Vector3.up * hop) + (rotation * (vertices[corner] - center) * scale);
            }
        }

        private void OnDisable()
        {
            _progressTween?.Kill();
            _isJiggling = false;
        }
    }
}
