using System;
using Game.Data;

namespace Game.Core
{
    public readonly struct RolledDie
    {
        private const double NoBonusPoints = 0;

        public RolledDie(DiceRow dice, int face)
            : this(dice, face, NoBonusPoints, isPerfect: false)
        {
        }

        private RolledDie(DiceRow dice, int face, double bonusPoints, bool isPerfect)
        {
            Dice = dice;
            Face = face;
            BonusPoints = bonusPoints;
            IsPerfect = isPerfect;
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

        // 기획서 5-2: 착지 순간 클릭에 성공한 주사위. 이 주사위 골드만 PERFECT 배율을 받는다.
        public bool IsPerfect { get; }

        public RolledDie MarkPerfect()
        {
            return new RolledDie(Dice, Face, BonusPoints, isPerfect: true);
        }

        public RolledDie RaiseFace(int amount)
        {
            int raisedFace = Math.Min(DiceFaceCounts.MaxFace, Face + amount);
            return new RolledDie(Dice, raisedFace, BonusPoints, IsPerfect);
        }

        public RolledDie RerollWithBonus(int rerolledFace, double bonusPoints)
        {
            return new RolledDie(Dice, rerolledFace, BonusPoints + bonusPoints, IsPerfect);
        }
    }
}
