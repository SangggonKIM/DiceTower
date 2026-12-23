using System;
using UnityEngine;

namespace Game.Common
{
    [Serializable]
    public sealed class FeelBurst
    {
        [SerializeField] private bool _usesSourceColor = true;
        [SerializeField] private Color _color = Color.white;
        [SerializeField] private int _count;
        [SerializeField] private float _maxSpeed;

        public FeelBurst(bool usesSourceColor, Color color, int count, float maxSpeed)
        {
            _usesSourceColor = usesSourceColor;
            _color = color;
            _count = count;
            _maxSpeed = maxSpeed;
        }

        public void Emit(IParticleBurstSpawner particleBurstSpawner, Vector2 worldPosition, Color sourceColor)
        {
            particleBurstSpawner.Burst(worldPosition, _usesSourceColor ? sourceColor : _color, _count, _maxSpeed);
        }
    }
}
