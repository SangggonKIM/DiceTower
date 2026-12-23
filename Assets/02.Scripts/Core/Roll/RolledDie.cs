using System;
using Game.Data;

namespace Game.Core
{
    public readonly struct RolledDie
    {
        private const double NoBonusPoints = 0;

        public RolledDie(DiceRow dice, int face)
            : this(dice, face, NoBonusPoints)
        {
        }

        private RolledDie(DiceRow dice, int face, double bonusPoints)
        {
            Dice = dice;
            Face = face;
            BonusPoints = bonusPoints;
        }

        public DiceRow Dice { get; }

        // 족보·홀짝 판정에 쓰는 최종 눈. LUCKY SIX로 다시 굴렸으면 다시 굴린 눈이다.
        public int Face { get; }

        // 기획서 6절 "적립 보너스": 점수(sum)에만 더해진다. 지금은 LUCKY SIX 적립뿐이다.
        public double BonusPoints { get; }

        public bool IsLuckySixRerolled
        {
            get { return BonusPoints > NoBonusPoints; }
        }

        public RolledDie RaiseFace(int amount)
        {
            int raisedFace = Math.Min(DiceFaceCounts.MaxFace, Face + amount);
            return new RolledDie(Dice, raisedFace, BonusPoints);
        }

        public RolledDie RerollWithBonus(int rerolledFace, double bonusPoints)
        {
            return new RolledDie(Dice, rerolledFace, BonusPoints + bonusPoints);
        }
    }
}
