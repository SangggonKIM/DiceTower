using UnityEngine;

namespace Game.UI
{
    // 이번 굴림 전광판 밑에 붙는 줄 하나. 왼쪽에 이름, 오른쪽에 값.
    public sealed class BreakdownLine
    {
        public BreakdownLine(string label, string value, Color color)
        {
            Label = label;
            Value = value;
            Color = color;
        }

        public string Label { get; }

        public string Value { get; }

        public Color Color { get; }
    }
}
