using UnityEngine;

namespace Game.Common
{
    public interface IFloatingTextSpawner
    {
        void ShowText(string text, Color color, Vector2 worldPosition);

        // scale: 기본 글자 크기에 곱한다.
        void ShowText(string text, Color color, Vector2 worldPosition, float scale);
    }
}
