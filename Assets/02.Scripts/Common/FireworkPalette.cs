using UnityEngine;

namespace Game.Common
{
    [CreateAssetMenu(menuName = "DiceTower/Effects/Firework Palette", fileName = "firework_palette")]
    public sealed class FireworkPalette : ScriptableObject
    {
        [SerializeField] private Color[] _colors = { Color.white };

        public Color PickRandom()
        {
            return _colors[Random.Range(0, _colors.Length)];
        }

        public Color PickInOrder(int order)
        {
            return _colors[order % _colors.Length];
        }
    }
}
