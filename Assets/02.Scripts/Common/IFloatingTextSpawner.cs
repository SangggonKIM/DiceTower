using UnityEngine;

namespace Game.Common
{
    public interface IFloatingTextSpawner
    {
        void ShowText(string text, Color color, Vector2 worldPosition);
    }
}
