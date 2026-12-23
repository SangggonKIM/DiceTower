using Game.Data;

namespace Game.Core
{
    // 이번 굴림의 흔들기 결과. 빠른 굴림·자동 굴림은 Quick(등급 없음, 보너스 없음)이다.
    public sealed class RollShake
    {
        private const double NoBonusMultiplier = 1;

        public static readonly RollShake Quick = new RollShake(null, NoBonusMultiplier);

        private RollShake(GaugeGrade grade, double goldMultiplier)
        {
            Grade = grade;
            GoldMultiplier = goldMultiplier;
        }

        public GaugeGrade Grade { get; }

        public double GoldMultiplier { get; }

        public bool IsCharged
        {
            get { return Grade != null; }
        }

        public static RollShake Charged(GaugeGrade grade)
        {
            return new RollShake(grade, grade.GoldMult);
        }
    }
}
