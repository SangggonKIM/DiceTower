using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 글자를 치면 그 글자가 통통 튀고, 바로 앞 글자들이 조금씩 늦게 따라 출렁인다.
    public sealed class TypingRippleView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _inputField;
        [SerializeField] private TextCharacterMover _characterMover;
        [SerializeField] private float _rippleSeconds = 0.42f;
        [Tooltip("친 글자가 튀어 오르는 높이(기준 해상도 px).")]
        [SerializeField] private float _typedHeight = 9f;
        [SerializeField] private float _deletedHeight = 4f;
        [Tooltip("출렁임이 앞쪽으로 번지는 글자 수.")]
        [SerializeField] private int _reachCharacters = 4;
        [Tooltip("한 글자 번질 때마다 늦어지는 정도(전체 시간 대비).")]
        [SerializeField, Range(0f, 0.2f)] private float _delayPerCharacter = 0.07f;
        [SerializeField] private float _swings = 1.5f;

        private InputFieldTyping _typing;

        private void Awake()
        {
            _typing = new InputFieldTyping(_inputField);
        }

        private void OnEnable()
        {
            _typing.OnTyped += RippleTyped;
            _typing.OnDeleted += RippleDeleted;
            _typing.StartListening();
        }

        private void OnDisable()
        {
            _typing.StopListening();
            _typing.OnTyped -= RippleTyped;
            _typing.OnDeleted -= RippleDeleted;
        }

        private void RippleTyped()
        {
            Ripple(_typedHeight);
        }

        private void RippleDeleted()
        {
            Ripple(_deletedHeight);
        }

        private void Ripple(float height)
        {
            int originIndex = _inputField.caretPosition - 1;
            _characterMover.Move(_rippleSeconds, (characterIndex, progress) => OffsetFrom(originIndex - characterIndex, progress, height));
        }

        private Vector2 OffsetFrom(int distance, float progress, float height)
        {
            if (distance < 0 || distance > _reachCharacters)
            {
                return Vector2.zero;
            }

            float delay = distance * _delayPerCharacter;
            float ownProgress = Mathf.Clamp01((progress - delay) / (1f - _reachCharacters * _delayPerCharacter));
            float remaining = 1f - ownProgress;
            float strength = 1f - distance / (_reachCharacters + 1f);
            return Vector2.up * (height * strength * remaining * remaining * Mathf.Sin(ownProgress * _swings * Mathf.PI * 2f));
        }
    }
}
