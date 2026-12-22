using Game.Data;

namespace Game.Core
{
    public sealed class DiceFaceRoller
    {
        private readonly IRandomSource _randomSource;

        public DiceFaceRoller(IRandomSource randomSource)
        {
            _randomSource = randomSource;
        }

        // FaceWeights[i]는 눈 (i + 1)의 가중치. Lucky는 (1,1,1,2,2,3)으로 높은 눈 쪽에 치우친다.
        public int RollFace(DiceRow dice)
        {
            double totalWeight = 0;
            foreach (double faceWeight in dice.FaceWeights)
            {
                totalWeight += faceWeight;
            }

            double pick = _randomSource.NextDouble() * totalWeight;
            for (int faceIndex = 0; faceIndex < dice.FaceWeights.Length; faceIndex++)
            {
                pick -= dice.FaceWeights[faceIndex];
                if (pick < 0)
                {
                    return faceIndex + DiceFaceCounts.MinFace;
                }
            }

            return DiceFaceCounts.MaxFace;
        }
    }
}
