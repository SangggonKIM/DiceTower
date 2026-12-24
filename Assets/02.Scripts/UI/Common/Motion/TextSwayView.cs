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

        private Tween _swaying;

        private void OnEnable()
        {
            _swaying = _characterMover.MoveRepeatedly(_swaySeconds, SwayAt);
        }

        private void OnDisable()
        {
            _swaying.Kill();
        }

        private Vector2 SwayAt(int characterIndex, float progress)
        {
            // 글자 순번으로 늦추면 줄마다 박자가 달라 위아래 줄이 서로 부딪친다. 가로 위치로 늦춰 여러 줄이 함께 움직이게 한다.
            float horizontalPosition = _text.textInfo.characterInfo[characterIndex].origin;
            float angle = (progress - (horizontalPosition / _waveLength)) * Mathf.PI * 2f;
            return new Vector2(Mathf.Cos(angle) * _width, Mathf.Sin(angle) * _height);
        }
    }
}
