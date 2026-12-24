using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using Random = UnityEngine.Random;

namespace Game.Ingame
{
    // 정착한 주사위 하나만 다시 던진다. 나온 눈을 읽을 틈을 주려고 잠깐 멈췄다가 튀어 오른다.
    public sealed class DiceRetosser
    {
        private const float ReverseSpinChance = 0.5f;

        private readonly DiceRetossSettings _settings;
        private readonly Dictionary<int, float> _waitingSecondsByDie = new Dictionary<int, float>();
        private readonly List<int> _waitingDice = new List<int>();

        public DiceRetosser(DiceRetossSettings settings)
        {
            _settings = settings;
        }

        public bool IsWaiting(int dieIndex)
        {
            return _waitingSecondsByDie.ContainsKey(dieIndex);
        }

        public void Enqueue(int dieIndex)
        {
            _waitingSecondsByDie[dieIndex] = _settings.HoldSeconds;
            _waitingDice.Add(dieIndex);
        }

        public void Clear()
        {
            _waitingSecondsByDie.Clear();
            _waitingDice.Clear();
        }

        public void Advance(float deltaTime, IReadOnlyList<PhysicsBody> dieBodies, Action<int> onTossed)
        {
            for (int waitingIndex = _waitingDice.Count - 1; waitingIndex >= 0; waitingIndex--)
            {
                int dieIndex = _waitingDice[waitingIndex];
                float remainingSeconds = _waitingSecondsByDie[dieIndex] - deltaTime;
                if (remainingSeconds > 0f)
                {
                    _waitingSecondsByDie[dieIndex] = remainingSeconds;
                    continue;
                }

                _waitingDice.RemoveAt(waitingIndex);
                _waitingSecondsByDie.Remove(dieIndex);
                Launch(dieBodies[dieIndex]);
                onTossed(dieIndex);
            }
        }

        private void Launch(PhysicsBody body)
        {
            float spinRadians = _settings.SpinDegrees * Mathf.Deg2Rad;
            float spinDirection = Random.value < ReverseSpinChance ? -1f : 1f;
            body.linearVelocity = new Vector2(
                Random.Range(-_settings.SideSpeed, _settings.SideSpeed),
                Random.Range(_settings.UpSpeedMin, _settings.UpSpeedMax));
            body.angularVelocity = spinRadians * spinDirection;
            body.awake = true;
        }
    }
}
