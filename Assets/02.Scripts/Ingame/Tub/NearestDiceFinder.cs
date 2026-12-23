using System.Collections.Generic;
using UnityEngine;

namespace Game.Ingame
{
    // 정착 효과(Explosive)는 굴림당 몇 번뿐이라 전체를 한 번 훑는다. count가 작아서 정렬 대신 작은 목록에 끼워 넣는다.
    public sealed class NearestDiceFinder
    {
        private readonly IDiceTubPoses _poses;

        public NearestDiceFinder(IDiceTubPoses poses)
        {
            _poses = poses;
        }

        public IReadOnlyList<int> FindNearestDice(int sourceIndex, int count)
        {
            Vector2 sourcePosition = _poses.GetDiePose(sourceIndex).Position;
            var nearestIndices = new List<int>(count + 1);
            var nearestDistances = new List<float>(count + 1);
            for (int dieIndex = 0; dieIndex < _poses.DieCount; dieIndex++)
            {
                if (dieIndex == sourceIndex)
                {
                    continue;
                }

                float distance = (_poses.GetDiePose(dieIndex).Position - sourcePosition).sqrMagnitude;
                int insertAt = nearestDistances.Count;
                while (insertAt > 0 && nearestDistances[insertAt - 1] > distance)
                {
                    insertAt--;
                }

                if (insertAt >= count)
                {
                    continue;
                }

                nearestDistances.Insert(insertAt, distance);
                nearestIndices.Insert(insertAt, dieIndex);
                if (nearestIndices.Count > count)
                {
                    nearestDistances.RemoveAt(count);
                    nearestIndices.RemoveAt(count);
                }
            }

            return nearestIndices;
        }
    }
}
