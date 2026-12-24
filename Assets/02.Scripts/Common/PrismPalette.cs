using UnityEngine;

namespace Game.Common
{
    // GENESIS(Legendary)의 무지갯빛에서 뽑은 색. 셰이더를 쓸 수 없는 폭죽과 파티클에 쓴다.
    public static class PrismPalette
    {
        private static readonly Color[] Colors =
        {
            new Color(0.62f, 0.93f, 1f),
            new Color(0.78f, 0.66f, 1f),
            new Color(1f, 0.64f, 0.92f),
            new Color(1f, 0.88f, 0.55f),
            new Color(0.68f, 1f, 0.87f),
        };

        public static Color PickRandom()
        {
            return Colors[Random.Range(0, Colors.Length)];
        }
    }
}
