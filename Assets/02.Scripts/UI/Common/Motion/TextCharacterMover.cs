using System;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 글자 하나하나의 위치를 옮긴다. TMP는 글이 바뀔 때마다 글자 그림을 새로 만들기 때문에,
    // 만들어질 때마다 다시 옮겨야 입력하는 도중에도 어긋나지 않는다.
    public sealed class TextCharacterMover : MonoBehaviour
    {
        private const int VerticesPerCharacter = 4;

        [SerializeField] private TMP_Text _text;

        private readonly List<CharacterMotion> _motions = new List<CharacterMotion>();
        private bool _isDisplaced;

        // offsetOf: (글자 순번, 진행도 0~1) → 옮길 거리(기준 해상도 px)
        public void Move(float seconds, Func<int, float, Vector2> offsetOf)
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            StartMotion(seconds, offsetOf);
        }

        // 멈추려면 돌려준 트윈을 Kill한다. 글이 비어 있거나 도중에 바뀌어도 계속 이어진다.
        public Tween MoveRepeatedly(float cycleSeconds, Func<int, float, Vector2> offsetOf)
        {
            return StartMotion(cycleSeconds, offsetOf).SetLoops(-1);
        }

        // 글을 막 바꾼 프레임에는 글자 정보가 아직 옛것이라 새로 만들고 센다.
        public int CountCharacters()
        {
            _text.ForceMeshUpdate();
            return _text.textInfo.characterCount;
        }

        private void OnEnable()
        {
            _text.OnPreRenderText += DisplaceCharacters;
        }

        private void OnDisable()
        {
            _text.OnPreRenderText -= DisplaceCharacters;
            // Kill이 목록에서 자기를 빼므로 뒤에서부터 돈다.
            for (int motionIndex = _motions.Count - 1; motionIndex >= 0; motionIndex--)
            {
                _motions[motionIndex].Progressing.Kill();
            }

            _motions.Clear();
            _isDisplaced = false;
        }

        private void LateUpdate()
        {
            bool isMoving = _motions.Count > 0;
            if (isMoving || _isDisplaced)
            {
                _text.ForceMeshUpdate();
            }

            _isDisplaced = isMoving;
        }

        private Tween StartMotion(float seconds, Func<int, float, Vector2> offsetOf)
        {
            var motion = new CharacterMotion(offsetOf);
            motion.Progressing = ValueTween.Create(0f, 1f, seconds, progress => motion.Progress = progress)
                .OnKill(() => _motions.Remove(motion));
            _motions.Add(motion);
            return motion.Progressing;
        }

        private void DisplaceCharacters(TMP_TextInfo textInfo)
        {
            if (_motions.Count == 0)
            {
                return;
            }

            for (int characterIndex = 0; characterIndex < textInfo.characterCount; characterIndex++)
            {
                TMP_CharacterInfo character = textInfo.characterInfo[characterIndex];
                if (!character.isVisible)
                {
                    continue;
                }

                Vector3 offset = SumOffsets(characterIndex);
                Vector3[] vertices = textInfo.meshInfo[character.materialReferenceIndex].vertices;
                for (int corner = 0; corner < VerticesPerCharacter; corner++)
                {
                    vertices[character.vertexIndex + corner] += offset;
                }
            }
        }

        private Vector2 SumOffsets(int characterIndex)
        {
            Vector2 sum = Vector2.zero;
            foreach (CharacterMotion motion in _motions)
            {
                sum += motion.OffsetOf(characterIndex, motion.Progress);
            }

            return sum;
        }

        private sealed class CharacterMotion
        {
            public readonly Func<int, float, Vector2> OffsetOf;
            public float Progress;
            public Tween Progressing;

            public CharacterMotion(Func<int, float, Vector2> offsetOf)
            {
                OffsetOf = offsetOf;
            }
        }
    }
}
