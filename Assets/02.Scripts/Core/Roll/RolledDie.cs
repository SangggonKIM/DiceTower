using System;
using Game.Data;

namespace Game.Core
{
    public readonly struct RolledDie
    {
        private const double NoBonusPoints = 0;
        private const double NoMultiplier = 1;

        public RolledDie(DiceRow dice, int face)
            : this(dice, face, NoBonusPoints, NoMultiplier, DieItemMarks.None)
        {
        }

        private RolledDie(DiceRow dice, int face, double bonusPoints, double itemGoldMultiplier, DieItemMarks itemMarks)
        {
            Dice = dice;
            Face = face;
            BonusPoints = bonusPoints;
            ItemGoldMultiplier = itemGoldMultiplier;
            ItemMarks = itemMarks;
        }

        public DiceRow Dice { get; }

        // 족보·홀짝 판정에 쓰는 최종 눈. LUCKY SIX로 다시 굴렸거나 아이템이 바꿨으면 바뀐 눈이다.
        public int Face { get; }

        // 기획서 6절 "적립 보너스": 점수(sum)에만 더해진다. 지금은 LUCKY SIX 적립뿐이다.
        public double BonusPoints { get; }

        // 이 주사위에만 붙은 아이템 골드 배율(DIAMOND DICE).
        public double ItemGoldMultiplier { get; }

        public DieItemMarks ItemMarks { get; }

        public bool IsLuckySixRerolled
        {
            get { return BonusPoints > NoBonusPoints; }
        }

        public RolledDie RaiseFace(int amount)
        {
            int raisedFace = Math.Min(DiceFaceCounts.MaxFace, Face + amount);
            return new RolledDie(Dice, raisedFace, BonusPoints, ItemGoldMultiplier, ItemMarks);
        }

        public RolledDie RerollWithBonus(int rerolledFace, double bonusPoints)
        {
            return new RolledDie(Dice, rerolledFace, BonusPoints + bonusPoints, ItemGoldMultiplier, ItemMarks);
        }

        public RolledDie ChangeFaceByItem(int face, DieItemMarks mark)
        {
            return new RolledDie(Dice, face, BonusPoints, ItemGoldMultiplier, ItemMarks | mark);
        }

        public RolledDie MultiplyGoldByItem(double multiplier, DieItemMarks mark)
        {
            return new RolledDie(Dice, Face, BonusPoints, ItemGoldMultiplier * multiplier, ItemMarks | mark);
        }
    }
}
