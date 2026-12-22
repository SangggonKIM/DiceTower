using UnityEngine;

namespace Game.Ingame
{
    public readonly struct DiePose
    {
        public DiePose(Vector2 position, float angleDegrees, float size)
        {
            Position = position;
            AngleDegrees = angleDegrees;
            Size = size;
        }

        public Vector2 Position { get; }

        public float AngleDegrees { get; }

        public float Size { get; }
    }
}
