using System;
using UnityEngine;

namespace Game.UI
{
    public static class ScoreIntensity
    {
        // 점수가 몇 골드에서 1e18까지 자릿수로 자라므로, 그대로 나누면 클리어 직전까지 0에 붙어 있다. 자릿수끼리 나눈다.
        public static float Calculate(double score, double goalScore)
        {
            return Mathf.Clamp01((float)(Math.Log10(1 + Math.Max(0, score)) / Math.Log10(1 + goalScore)));
        }
    }
}
