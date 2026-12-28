using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 뽑기 틀의 테두리 전구. 나눠 그린 전구 묶음을 차례로 켜서 불빛이 테두리를 돌게 한다.
    public sealed class LootLampsView : MonoBehaviour
    {
        [SerializeField] private Image[] _lampGroups;
        [SerializeField, Min(0.02f)] private float _restingStepSeconds = 0.28f;
        [SerializeField, Min(0.02f)] private float _spinningStepSeconds = 0.05f;
        [SerializeField, Min(0.02f)] private float _blinkStepSeconds = 0.07f;
        [SerializeField, Min(0f)] private float _blinkSeconds = 0.7f;

        private float _stepSeconds;
        private float _secondsToNextStep;
        private float _blinkRemainingSeconds;
        private int _step;

        public void Rest()
        {
            _stepSeconds = _restingStepSeconds;
            _blinkRemainingSeconds = 0f;
        }

        public void Spin()
        {
            _stepSeconds = _spinningStepSeconds;
            _secondsToNextStep = 0f;
        }

        // 당첨 순간 모든 전구가 함께 깜빡인 뒤 느린 불빛으로 돌아간다.
        public void BlinkAll()
        {
            Rest();
            _blinkRemainingSeconds = _blinkSeconds;
            _secondsToNextStep = 0f;
            _step = 0;
        }

        private void OnEnable()
        {
            Rest();
        }

        private void Update()
        {
            _blinkRemainingSeconds -= Time.unscaledDeltaTime;
            _secondsToNextStep -= Time.unscaledDeltaTime;
            if (_secondsToNextStep > 0f)
            {
                return;
            }

            bool isBlinking = _blinkRemainingSeconds > 0f;
            _secondsToNextStep = isBlinking ? _blinkStepSeconds : _stepSeconds;
            for (int group = 0; group < _lampGroups.Length; group++)
            {
                _lampGroups[group].enabled = isBlinking ? _step % 2 == 0 : _step % _lampGroups.Length == group;
            }

            _step++;
        }
    }
}
