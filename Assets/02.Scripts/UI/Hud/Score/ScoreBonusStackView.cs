using System.Collections.Generic;
using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.UI
{
    // 이번 굴림 전광판 밑으로 줄 패널을 하나씩 늘어뜨린다. 아래 줄일수록 크다.
    public sealed class ScoreBonusStackView : MonoBehaviour
    {
        private const string SumLabel = "SUM";

        [SerializeField] private ScoreBonusRow _rowPrefab;
        [SerializeField] private RectTransform _rowRoot;
        [SerializeField] private Color _sumColor = Color.white;
        [SerializeField, Min(0.1f)] private float _firstRowScale = 0.85f;
        [SerializeField, Min(0f)] private float _scalePerRow = 0.08f;
        [SerializeField, Min(0.1f)] private float _maxRowScale = 1.45f;
        [SerializeField, Min(0f)] private float _rowGap = 9f;
        [Tooltip("줄이 많아 이 높이를 넘으면 전체를 같은 비율로 줄인다.")]
        [SerializeField, Min(1f)] private float _maxStackHeight = 560f;
        [SerializeField, Min(1f)] private float _maxRowWidth = 390f;
        [Tooltip("줄이 전광판 뒤에 완전히 숨는 높이.")]
        [SerializeField] private float _hiddenY = 70f;

        private readonly List<ScoreBonusRow> _rows = new List<ScoreBonusRow>();
        private ComponentPool<ScoreBonusRow> _rowPool;
        private ScoreBonusRow _sumRow;
        private float _nextRowY;
        private float _fitScale;

        // rowCount: 이번 굴림에서 보일 줄 수(SUM 포함).
        public void BeginRoll(int rowCount)
        {
            _rowPool ??= new ComponentPool<ScoreBonusRow>(_rowPrefab, _rowRoot);
            foreach (ScoreBonusRow row in _rows)
            {
                _rowPool.Return(row);
            }

            _rows.Clear();
            _sumRow = null;
            _nextRowY = 0f;
            _fitScale = CalculateFitScale(rowCount);
        }

        public void ShowSum(double scoreSum, float strength)
        {
            string sum = NumberFormatter.Format(scoreSum);
            if (_sumRow == null)
            {
                _sumRow = AddRow(new BreakdownLine(SumLabel, sum, _sumColor), strength);
                return;
            }

            _sumRow.RenderValue(sum);
            _sumRow.Bounce(strength);
        }

        public ScoreBonusRow AddRow(BreakdownLine line, float strength)
        {
            ScoreBonusRow row = _rowPool.Rent();
            row.Render(line);
            float scale = Mathf.Min(CalculateRowScale(_rows.Count) * _fitScale, _maxRowWidth / row.Size.x);
            float previousRowY = _rows.Count == 0 ? _hiddenY : _nextRowY + (row.Size.y * scale);
            row.Drop(previousRowY, _nextRowY, scale, strength);
            _nextRowY -= (row.Size.y * scale) + _rowGap;
            _rows.Add(row);
            return row;
        }

        public void BounceLastRow(float strength)
        {
            _rows[_rows.Count - 1].Bounce(strength);
        }

        public void BounceAll(float strength)
        {
            foreach (ScoreBonusRow row in _rows)
            {
                row.Bounce(strength);
            }
        }

        public void FoldUp()
        {
            foreach (ScoreBonusRow row in _rows)
            {
                row.FoldUp(_hiddenY, ReturnRow);
            }
        }

        private void ReturnRow(ScoreBonusRow row)
        {
            _rows.Remove(row);
            _rowPool.Return(row);
        }

        private float CalculateRowScale(int rowIndex)
        {
            return Mathf.Min(_maxRowScale, _firstRowScale + (_scalePerRow * rowIndex));
        }

        private float CalculateFitScale(int rowCount)
        {
            float rowHeight = ((RectTransform)_rowPrefab.transform).rect.height;
            float stackHeight = 0f;
            for (int rowIndex = 0; rowIndex < rowCount; rowIndex++)
            {
                stackHeight += rowHeight * CalculateRowScale(rowIndex);
            }

            float availableHeight = _maxStackHeight - (_rowGap * (rowCount - 1));
            return Mathf.Min(1f, availableHeight / stackHeight);
        }
    }
}
