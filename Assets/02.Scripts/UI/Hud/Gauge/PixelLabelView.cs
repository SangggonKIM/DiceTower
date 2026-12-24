using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도트 글자 그림을 한 글자씩 놓아 쓴다. TMP 글꼴은 한 칸이 배경 도트(3px)와 달라서 게이지 안에서 어긋나 보인다.
    public sealed class PixelLabelView : MonoBehaviour
    {
        private const string GlyphOrder = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ.!x";

        [Tooltip("gauge_glyphs의 칸 순서 그대로.")]
        [SerializeField] private Sprite[] _glyphs = Array.Empty<Sprite>();
        [SerializeField] private Image[] _letters = Array.Empty<Image>();
        [Tooltip("글자 사이 간격(기준 해상도 px).")]
        [SerializeField] private float _advance = 18f;
        [Tooltip("0이면 왼쪽, 0.5면 가운데, 1이면 오른쪽 맞춤.")]
        [SerializeField, Range(0f, 1f)] private float _alignment = 0.5f;

        public void Show(string text, Color color)
        {
            float firstX = -(text.Length - 1) * _advance * _alignment;
            for (int letterIndex = 0; letterIndex < _letters.Length; letterIndex++)
            {
                Image letter = _letters[letterIndex];
                int glyphIndex = letterIndex < text.Length ? GlyphOrder.IndexOf(text[letterIndex]) : -1;
                letter.enabled = glyphIndex >= 0;
                if (glyphIndex < 0)
                {
                    continue;
                }

                letter.sprite = _glyphs[glyphIndex];
                letter.color = color;
                letter.rectTransform.anchoredPosition = PixelGrid.Snap(new Vector2(firstX + letterIndex * _advance, 0f));
            }
        }
    }
}
