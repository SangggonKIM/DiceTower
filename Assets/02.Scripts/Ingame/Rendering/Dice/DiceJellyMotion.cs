using System.Collections.Generic;
using UnityEngine;

namespace Game.Ingame
{
    // 바닥이나 다른 주사위에 부딪힌 주사위가 젤리처럼 눌렸다 출렁인다. 물리 바디의 속도 변화만 읽고, 그릴 때만 늘리고 줄인다.
    public sealed class DiceJellyMotion
    {
        private const float WidenRatio = 0.8f;
        private const float SettledStrength = 0.02f;
        private const float StoppedSeconds = 0.05f;

        private readonly DiceJellySettings _settings;
        private readonly List<JellyDie> _dice = new List<JellyDie>();

        public DiceJellyMotion(DiceJellySettings settings)
        {
            _settings = settings;
        }

        public void Clear()
        {
            _dice.Clear();
        }

        // 주사위 자신의 가로·세로 배율을 돌려준다.
        public Vector2 Advance(int dieIndex, DiePose pose, float deltaTime)
        {
            while (_dice.Count <= dieIndex)
            {
                _dice.Add(new JellyDie(pose.Position));
            }

            JellyDie die = _dice[dieIndex];
            die.WobbleSeconds += deltaTime;
            die.SecondsSinceMove += deltaTime;

            // 물리는 화면보다 드물게 움직이는 프레임이 있어서, 자리가 바뀐 프레임에만 그동안의 시간으로 속도를 잰다.
            if (pose.Position != die.Position && die.SecondsSinceMove > 0f)
            {
                Vector2 velocity = (pose.Position - die.Position) / (die.SecondsSinceMove * pose.Size);
                ChangeVelocity(ref die, velocity, pose.AngleDegrees);
                die.Position = pose.Position;
                die.HasVelocity = true;
                die.SecondsSinceMove = 0f;
            }
            else if (die.SecondsSinceMove > StoppedSeconds && die.Velocity != Vector2.zero)
            {
                ChangeVelocity(ref die, Vector2.zero, pose.AngleDegrees);
            }

            _dice[dieIndex] = die;
            return StretchOf(die);
        }

        private void ChangeVelocity(ref JellyDie die, Vector2 velocity, float angleDegrees)
        {
            Vector2 velocityChange = velocity - die.Velocity;
            float strength = _settings.StrengthOf(velocityChange.magnitude);
            if (die.HasVelocity && strength > FadedStrengthOf(die))
            {
                die.Strength = strength;
                die.WobbleSeconds = 0f;
                die.IsSquashedSideways = IsAlongOwnWidth(velocityChange, angleDegrees);
            }

            die.Velocity = velocity;
        }

        private static bool IsAlongOwnWidth(Vector2 worldDirection, float angleDegrees)
        {
            Vector2 ownDirection = Quaternion.Euler(0f, 0f, -angleDegrees) * worldDirection;
            return Mathf.Abs(ownDirection.x) > Mathf.Abs(ownDirection.y);
        }

        private float FadedStrengthOf(JellyDie die)
        {
            return die.Strength * Mathf.Exp(-die.WobbleSeconds * _settings.Damping);
        }

        private Vector2 StretchOf(JellyDie die)
        {
            float fadedStrength = FadedStrengthOf(die);
            if (fadedStrength < SettledStrength)
            {
                return Vector2.one;
            }

            float squash = fadedStrength * _settings.MaxSquash * Mathf.Cos(die.WobbleSeconds * _settings.WobblesPerSecond * Mathf.PI * 2f);
            float pressed = 1f - squash;
            float widened = 1f + (squash * WidenRatio);
            return die.IsSquashedSideways ? new Vector2(pressed, widened) : new Vector2(widened, pressed);
        }

        private struct JellyDie
        {
            public Vector2 Position;
            public Vector2 Velocity;
            public bool HasVelocity;
            public float SecondsSinceMove;
            public float Strength;
            public float WobbleSeconds;
            public bool IsSquashedSideways;

            public JellyDie(Vector2 position)
            {
                this = default;
                Position = position;
            }
        }
    }
}
