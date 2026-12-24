using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 목표의 자릿수만큼 늘어선 전구. 전구 하나가 0 하나다.
    public sealed class JackpotBulbRowView : MonoBehaviour
    {
        private const int NoFlow = -1;

        [Tooltip("왼쪽부터 쓴다. 목표 자릿수보다 많이 놓아 둔다.")]
        [SerializeField] private JackpotBulb[] _bulbs;
        [SerializeField, Min(1f)] private float _rowWidth = 342f;
        [SerializeField, Min(1f)] private float _widestSpacing = 18f;
        [SerializeField, Min(0.01f)] private float _lightUpInterval = 0.05f;
        [Tooltip("불빛이 다음 전구로 넘어가는 시간.")]
        [SerializeField, Min(0.01f)] private float _flowInterval = 0.045f;
        [Tooltip("흐르는 불빛 사이의 전구 수.")]
        [SerializeField, Min(2)] private int _flowSpacing = 6;

        private int _shownCount;
        private int _litCount;
        private bool _isFlowing;
        private int _flowStep = NoFlow;
        private Sequence _lightingUp;

        public void Show(int bulbCount, int litCount)
        {
            _lightingUp?.Kill();
            _shownCount = Mathf.Min(bulbCount, _bulbs.Length);
            _litCount = Mathf.Min(litCount, _shownCount);
            float spacing = Mathf.Min(_widestSpacing, Mathf.Floor(_rowWidth / _shownCount / PixelGrid.CellSize) * PixelGrid.CellSize);
            float firstX = -(_shownCount - 1) * spacing * 0.5f;
            for (int bulbIndex = 0; bulbIndex < _bulbs.Length; bulbIndex++)
            {
                _bulbs[bulbIndex].Place(bulbIndex < _shownCount, firstX + bulbIndex * spacing);
                _bulbs[bulbIndex].SetLit(bulbIndex < _litCount);
            }

            _flowStep = NoFlow;
        }

        // onBulbLit에는 이번에 새로 켜진 전구 중 몇 번째인지(0부터) 넘긴다. 다 켜질 때까지 걸리는 시간을 돌려준다.
        public float LightUpTo(int litCount, Action<int> onBulbLit)
        {
            int firstNewBulb = _litCount;
            litCount = Mathf.Min(litCount, _shownCount);
            _lightingUp?.Kill();
            _lightingUp = DOTween.Sequence().SetUpdate(true);
            for (int bulbIndex = firstNewBulb; bulbIndex < litCount; bulbIndex++)
            {
                JackpotBulb bulb = _bulbs[bulbIndex];
                int newLitCount = bulbIndex + 1;
                int newBulbIndex = bulbIndex - firstNewBulb;
                _lightingUp.InsertCallback(newBulbIndex * _lightUpInterval, () =>
                {
                    _litCount = newLitCount;
                    bulb.PopOn();
                    onBulbLit(newBulbIndex);
                });
            }

            return Mathf.Max(0, litCount - firstNewBulb) * _lightUpInterval;
        }

        public void SetFlowing(bool isFlowing)
        {
            _isFlowing = isFlowing;
            if (!isFlowing)
            {
                BrightenFlowingBulbs(NoFlow);
            }
        }

        private void Update()
        {
            if (!_isFlowing)
            {
                return;
            }

            int flowStep = (int)(Time.unscaledTime / _flowInterval) % _flowSpacing;
            if (flowStep != _flowStep)
            {
                BrightenFlowingBulbs(flowStep);
            }
        }

        private void OnDisable()
        {
            _lightingUp?.Kill();
        }

        private void BrightenFlowingBulbs(int flowStep)
        {
            _flowStep = flowStep;
            for (int bulbIndex = 0; bulbIndex < _litCount; bulbIndex++)
            {
                _bulbs[bulbIndex].SetGlaring(flowStep != NoFlow && bulbIndex % _flowSpacing == flowStep);
            }
        }
    }
}
