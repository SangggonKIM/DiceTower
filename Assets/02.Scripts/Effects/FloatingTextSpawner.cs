using Game.Common;
using UnityEngine;

namespace Game.Effects
{
    public sealed class FloatingTextSpawner : MonoBehaviour, IFloatingTextSpawner
    {
        [SerializeField] private FloatingText _textPrefab;
        [SerializeField] private Transform _textRoot;

        private ComponentPool<FloatingText> _textPool;

        public void ShowText(string text, Color color, Vector2 worldPosition)
        {
            _textPool ??= new ComponentPool<FloatingText>(_textPrefab, _textRoot);
            _textPool.Rent().Play(text, color, worldPosition, _textPool.Return);
        }
    }
}
