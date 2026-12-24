using System;
using System.Collections.Generic;
using Game.Ingame;
using UnityEngine;

namespace Game.UI
{
    // 주사위 점수를 더하는 순서: 맨 아래 줄부터 위로, 줄 안에서는 왼쪽에서 오른쪽으로.
    // 위로 갈수록 한 번에 훑는 줄이 1 → 2 → 3으로, 주사위가 많을수록 옆으로 묶는 수가 1 → 2 → 3으로 늘어난다.
    [Serializable]
    public sealed class DiceScoreGrouping
    {
        [Tooltip("같은 줄 수로 이만큼 훑고 나면 한 번에 훑는 줄을 하나 늘린다.")]
        [SerializeField, Min(1)] private int _sweepsBeforeMoreRows = 2;
        [SerializeField, Min(1)] private int _maxRowsAtOnce = 3;
        [Tooltip("주사위가 이만큼 있으면 옆으로 2개씩 묶는다.")]
        [SerializeField, Min(2)] private int _pairDiceCount = 13;
        [Tooltip("주사위가 이만큼 있으면 옆으로 3개씩 묶는다.")]
        [SerializeField, Min(3)] private int _tripleDiceCount = 31;
        [Tooltip("점수가 오르는 횟수의 최대. 3개씩 묶어도 넘치면 옆으로 더 넓게 묶는다.")]
        [SerializeField, Min(1)] private int _maxStepCount = 48;

        public List<List<int>> GroupDice(IDiceTubPoses poses, int diceCount)
        {
            List<RowSweep> sweeps = JoinRows(SplitIntoRows(poses, diceCount));
            int columnCount = CountColumnsAtOnce(diceCount);
            while (CountSteps(sweeps, columnCount) > _maxStepCount && columnCount < diceCount)
            {
                columnCount++;
            }

            var groups = new List<List<int>>();
            foreach (RowSweep sweep in sweeps)
            {
                sweep.DieIndices.Sort((left, right) => poses.GetDiePose(left).Position.x.CompareTo(poses.GetDiePose(right).Position.x));
                int groupCount = sweep.CountGroups(columnCount);
                for (int groupIndex = 0; groupIndex < groupCount; groupIndex++)
                {
                    int start = sweep.DieIndices.Count * groupIndex / groupCount;
                    int end = sweep.DieIndices.Count * (groupIndex + 1) / groupCount;
                    groups.Add(sweep.DieIndices.GetRange(start, end - start));
                }
            }

            return groups;
        }

        private static List<List<int>> SplitIntoRows(IDiceTubPoses poses, int diceCount)
        {
            float bottomY = float.MaxValue;
            for (int dieIndex = 0; dieIndex < diceCount; dieIndex++)
            {
                bottomY = Mathf.Min(bottomY, poses.GetDiePose(dieIndex).Position.y);
            }

            var rowsByHeight = new SortedDictionary<int, List<int>>();
            for (int dieIndex = 0; dieIndex < diceCount; dieIndex++)
            {
                DiePose pose = poses.GetDiePose(dieIndex);
                int rowIndex = Mathf.RoundToInt((pose.Position.y - bottomY) / pose.Size);
                if (!rowsByHeight.TryGetValue(rowIndex, out List<int> row))
                {
                    row = new List<int>();
                    rowsByHeight.Add(rowIndex, row);
                }

                row.Add(dieIndex);
            }

            return new List<List<int>>(rowsByHeight.Values);
        }

        private static int CountSteps(List<RowSweep> sweeps, int columnCount)
        {
            int stepCount = 0;
            foreach (RowSweep sweep in sweeps)
            {
                stepCount += sweep.CountGroups(columnCount);
            }

            return stepCount;
        }

        private List<RowSweep> JoinRows(List<List<int>> rows)
        {
            var sweeps = new List<RowSweep>();
            int nextRow = 0;
            while (nextRow < rows.Count)
            {
                int rowsAtOnce = Mathf.Min(_maxRowsAtOnce, 1 + (sweeps.Count / _sweepsBeforeMoreRows));
                int rowCount = Mathf.Min(rowsAtOnce, rows.Count - nextRow);
                var dieIndices = new List<int>();
                for (int rowOffset = 0; rowOffset < rowCount; rowOffset++)
                {
                    dieIndices.AddRange(rows[nextRow + rowOffset]);
                }

                sweeps.Add(new RowSweep(dieIndices, rowCount));
                nextRow += rowCount;
            }

            return sweeps;
        }

        private int CountColumnsAtOnce(int diceCount)
        {
            if (diceCount >= _tripleDiceCount)
            {
                return 3;
            }

            return diceCount >= _pairDiceCount ? 2 : 1;
        }

        // 왼쪽에서 오른쪽으로 한 번에 훑는 줄 묶음.
        private readonly struct RowSweep
        {
            private readonly int _rowCount;

            public RowSweep(List<int> dieIndices, int rowCount)
            {
                DieIndices = dieIndices;
                _rowCount = rowCount;
            }

            public List<int> DieIndices { get; }

            public int CountGroups(int columnCount)
            {
                return Mathf.CeilToInt((float)DieIndices.Count / (columnCount * _rowCount));
            }
        }
    }
}
