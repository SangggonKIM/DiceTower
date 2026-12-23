using Game.Data;
using UnityEngine;

namespace Game.UI
{
    public sealed class BreakdownLine
    {
        public BreakdownLine(string text, Color color, ComboTier tier)
        {
            Text = text;
            Color = color;
            Tier = tier;
        }

        public string Text { get; }

        public Color Color { get; }

        // 족보 줄만 있다. 흔들림·플래시 단계를 정한다.
        public ComboTier Tier { get; }
    }
}
