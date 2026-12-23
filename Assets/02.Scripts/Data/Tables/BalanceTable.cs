using System;
using System.Collections.Generic;

namespace Game.Data
{
    [Serializable]
    public sealed class BalanceTable
    {
        public double StartGold;
        public string StartDiceId;
        public int StartDiceCount;
        public int MaxDiceCount;

        // 누적이 아니라 한 번의 굴림으로 번 골드 기준이다.
        public double ClearGold;

        public DicePriceSettings DicePrice;
        public MilestoneSettings Milestone;
        public GaugeSettings Gauge;
        public GenesisSettings Genesis;
        public RankUpSettings RankUp;

        // 클리어 뒤 다음 기록 목표 = ClearGold × RecordGoalStep^k.
        public double RecordGoalStep;

        public double[] SpeedOptions;
        public double QuickShakeSeconds;

        // 넘기면 남은 주사위를 강제로 정지시킨다.
        public double SettleTimeoutSeconds;

        public IReadOnlyList<string> Validate()
        {
            var errors = new List<string>();
            if (StartGold < 0)
            {
                errors.Add("BalanceTable.StartGold는 0 이상이어야 한다.");
            }

            if (string.IsNullOrEmpty(StartDiceId) || StartDiceCount < 0)
            {
                errors.Add("BalanceTable: StartDiceId가 없거나 StartDiceCount가 음수다.");
            }

            if (MaxDiceCount < 1 || StartDiceCount > MaxDiceCount)
            {
                errors.Add("BalanceTable: MaxDiceCount는 1 이상이고 StartDiceCount 이상이어야 한다.");
            }

            if (ClearGold <= 0)
            {
                errors.Add("BalanceTable.ClearGold는 0보다 커야 한다.");
            }

            if (DicePrice == null || DicePrice.Base <= 0 || DicePrice.ExponentScale <= 0 || DicePrice.CountPower <= 0)
            {
                errors.Add("BalanceTable.DicePrice 값은 모두 0보다 커야 한다.");
            }

            if (Milestone == null || Milestone.Interval < 1 || Milestone.FirstMult <= 1 || Milestone.MultStep < 0)
            {
                errors.Add("BalanceTable.Milestone: Interval >= 1, FirstMult > 1, MultStep >= 0 이어야 한다.");
            }

            if (Gauge == null)
            {
                errors.Add("BalanceTable.Gauge가 없다.");
            }
            else
            {
                if (Gauge.FillSeconds <= 0 || Gauge.TapSeconds <= 0 || Gauge.MaxValue <= 0 || Gauge.CancelBelow < 0)
                {
                    errors.Add("BalanceTable.Gauge: FillSeconds, TapSeconds, MaxValue는 0보다 크고 CancelBelow는 0 이상이어야 한다.");
                }

                if (Gauge.Grades == null || Gauge.Grades.Length == 0)
                {
                    errors.Add("BalanceTable.Gauge.Grades가 비어 있다.");
                }
                else
                {
                    for (int i = 0; i < Gauge.Grades.Length; i++)
                    {
                        GaugeGrade grade = Gauge.Grades[i];
                        if (grade.Max <= grade.Min || grade.GoldMult <= 0)
                        {
                            errors.Add($"BalanceTable.Gauge.Grades '{grade.Id}': Max > Min, GoldMult > 0 이어야 한다.");
                        }

                        if (i > 0 && Math.Abs(grade.Min - Gauge.Grades[i - 1].Max) > 1e-9)
                        {
                            errors.Add($"BalanceTable.Gauge.Grades '{grade.Id}': 앞 등급의 Max와 이어져야 한다(빈 구간 금지).");
                        }
                    }
                }
            }

            if (Genesis == null || Genesis.MaxGainPerRoll < 0)
            {
                errors.Add("BalanceTable.Genesis.MaxGainPerRoll은 0 이상이어야 한다.");
            }

            if (RankUp == null || RankUp.Base <= 0 || RankUp.Growth < 1 || string.IsNullOrEmpty(RankUp.TopDiceId))
            {
                errors.Add("BalanceTable.RankUp: Base > 0, Growth >= 1 이고 TopDiceId가 있어야 한다.");
            }

            if (RecordGoalStep <= 1)
            {
                errors.Add("BalanceTable.RecordGoalStep은 1보다 커야 한다.");
            }

            if (SpeedOptions == null || SpeedOptions.Length == 0)
            {
                errors.Add("BalanceTable.SpeedOptions가 비어 있다.");
            }

            if (QuickShakeSeconds <= 0 || SettleTimeoutSeconds <= 0)
            {
                errors.Add("BalanceTable: QuickShakeSeconds, SettleTimeoutSeconds는 0보다 커야 한다.");
            }

            return errors;
        }
    }

    // 통이 꽉 찬 뒤 승급 상점. 다음 승급 가격 = Base × Growth^s, s = 모든 주사위가 시작 주사위였다면 지금까지 한 승급 수.
    // TopDiceId까지만 올린다(시작 주사위에서 RankUpTo를 따라가는 사다리 위에 있어야 한다).
    [Serializable]
    public sealed class RankUpSettings
    {
        public double Base;
        public double Growth;
        public string TopDiceId;
    }

    // 현재 보유 n개일 때 다음 주사위 가격 = Base × 10^(ExponentScale × n^CountPower)
    [Serializable]
    public sealed class DicePriceSettings
    {
        public double Base;
        public double ExponentScale;
        public double CountPower;
    }

    // 보유 Interval개마다 곱해지는 k번째 배율 = FirstMult + MultStep × (k - 1)
    [Serializable]
    public sealed class MilestoneSettings
    {
        public int Interval;
        public double FirstMult;
        public double MultStep;
    }

    // 게이지 1.0 = 100%. 토스 세기 배율 = TossPowerBase + TossPowerScale × 게이지, CancelBelow 미만은 굴림 취소.
    [Serializable]
    public sealed class GaugeSettings
    {
        public double FillSeconds;
        public double TapSeconds;
        public double MaxValue;
        public double CancelBelow;
        public double TossPowerBase;
        public double TossPowerScale;
        public GaugeGrade[] Grades;
    }

    // Min 이상 Max 미만이 이 등급이고, 마지막 등급만 Max를 포함한다.
    [Serializable]
    public sealed class GaugeGrade
    {
        public string Id;
        public double Min;
        public double Max;

        // 이번 굴림 전체 골드에 곱한다.
        public double GoldMult;
    }

    [Serializable]
    public sealed class GenesisSettings
    {
        // 0이면 상한 없음. 기획서 18절 재시뮬레이션 후 확정한다.
        public int MaxGainPerRoll;
    }
}
