using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Game.UI
{
    // 효과 설명에서 배수·점수와 핵심 단어에 색을 입힌다. 문구 자체는 바꾸지 않는다.
    public static class EffectTextHighlighter
    {
        private const string AmountPattern = @"x\d+|\d+점";

        public static string Highlight(string description, string[] words, Color amountColor, Color wordColor)
        {
            string pattern = $"(?<amount>{AmountPattern})";
            if (words.Length > 0)
            {
                pattern += $"|(?<word>{string.Join("|", Array.ConvertAll(words, Regex.Escape))})";
            }

            return Regex.Replace(description, pattern, found => Paint(found.Value, found.Groups["amount"].Success ? amountColor : wordColor));
        }

        public static string Paint(string text, Color color)
        {
            return $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{text}</color>";
        }
    }
}
