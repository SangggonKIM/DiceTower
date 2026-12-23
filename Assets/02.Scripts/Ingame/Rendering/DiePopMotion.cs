using System.Collections.Generic;
using UnityEngine;

namespace Game.Ingame
{
    // 점수가 붙는 주사위가 제자리에서 튀고 기우는 움직임. 물리 바디는 건드리지 않고 그릴 때만 자리를 옮긴다.
    public sealed class DiePopMotion
    {
        private const float PopSeconds = 0.2f;
        private const float HopHeightRatio = 0.35f;
        private const float TiltDegrees = 12f;
        private const float GrowRatio = 0.12f;

        private readonly Dictionary<int, ActivePop> _popByDie = new Dictionary<int, ActivePop>();
        private readonly List<int> _finishedDice = new List<int>();
        private float _elapsedSeconds;

        public void Pop(int dieIndex, float strength)
        {
            // 옆 주사위끼리 반대로 기울어야 여러 개가 한꺼번에 튀어도 한 덩어리로 보이지 않는다.
            float tiltDirection = dieIndex % 2 == 0 ? 1f : -1f;
            _popByDie[dieIndex] = new ActivePop(_elapsedSeconds, strength, tiltDirection);
        }

        public void Advance(float deltaTime)
        {
            _elapsedSeconds += deltaTime;
            _finishedDice.Clear();
            foreach (KeyValuePair<int, ActivePop> entry in _popByDie)
            {
                if (_elapsedSeconds - entry.Value.StartSeconds >= PopSeconds)
                {
                    _finishedDice.Add(entry.Key);
                }
            }

            foreach (int dieIndex in _finishedDice)
            {
                _popByDie.Remove(dieIndex);
            }
        }

        public DiePose ApplyTo(int dieIndex, DiePose restPose)
        {
            if (!_popByDie.TryGetValue(dieIndex, out ActivePop pop))
            {
                return restPose;
            }

            float progress = (_elapsedSeconds - pop.StartSeconds) / PopSeconds;
            float lift = Mathf.Sin(progress * Mathf.PI) * pop.Strength;
            Vector2 position = restPose.Position + (Vector2.up * (lift * HopHeightRatio * restPose.Size));
            float angle = restPose.AngleDegrees + (lift * TiltDegrees * pop.TiltDirection);
            return new DiePose(position, angle, restPose.Size * (1f + (lift * GrowRatio)));
        }

        public void Clear()
        {
            _popByDie.Clear();
        }

        private readonly struct ActivePop
        {
            public ActivePop(float startSeconds, float strength, float tiltDirection)
            {
                StartSeconds = startSeconds;
                Strength = strength;
                TiltDirection = tiltDirection;
            }

            public float StartSeconds { get; }

            public float Strength { get; }

            public float TiltDirection { get; }
        }
    }
}
