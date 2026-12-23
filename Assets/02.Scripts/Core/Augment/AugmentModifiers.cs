using System.Collections.Generic;

namespace Game.Core
{
    // 보유 증강을 합친 결과. 점수 계산과 굴림이 이 값만 읽는다.
    public sealed class AugmentModifiers
    {
        private const double NoMultiplier = 1;

        private readonly Dictionary<string, double> _diceGoldMultiplierById = new Dictionary<string, double>();
        private readonly Dictionary<string, double> _comboBonusMultiplierById = new Dictionary<string, double>();

        public double OddFaceGoldMultiplier { get; private set; } = NoMultiplier;

        public double EvenFaceGoldMultiplier { get; private set; } = NoMultiplier;

        // 0이면 LUCKY SIX 없음.
        public double LuckySixBonusPoints { get; set; }

        public bool HasLuckySix
        {
            get { return LuckySixBonusPoints > 0; }
        }

        public void MultiplyOddFaceGold(double factor)
        {
            OddFaceGoldMultiplier *= factor;
        }

        public void MultiplyEvenFaceGold(double factor)
        {
            EvenFaceGoldMultiplier *= factor;
        }

        public void MultiplyDiceGold(string diceId, double factor)
        {
            _diceGoldMultiplierById[diceId] = GetDiceGoldMultiplier(diceId) * factor;
        }

        public void MultiplyComboBonus(string comboId, double factor)
        {
            _comboBonusMultiplierById[comboId] = GetComboBonusMultiplier(comboId) * factor;
        }

        // 홀/짝은 PIP+를 더하기 전의 실제 눈으로 판정한다(기획서 6절).
        public double GetDieGoldMultiplier(int face, string diceId)
        {
            double faceMultiplier = face % 2 == 1 ? OddFaceGoldMultiplier : EvenFaceGoldMultiplier;
            return faceMultiplier * GetDiceGoldMultiplier(diceId);
        }

        public double GetComboBonusMultiplier(string comboId)
        {
            return _comboBonusMultiplierById.TryGetValue(comboId, out double multiplier) ? multiplier : NoMultiplier;
        }

        private double GetDiceGoldMultiplier(string diceId)
        {
            return _diceGoldMultiplierById.TryGetValue(diceId, out double multiplier) ? multiplier : NoMultiplier;
        }
    }
}
