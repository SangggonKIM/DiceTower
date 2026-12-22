using System;
using System.Collections.Generic;

namespace Game.Data
{
    // 한 행으로 표현되지 않는 전역 수치 (기획서 5, 8, 9, 12, 14절)
    [Serializable]
    public sealed class BalanceTable
    {
        public double StartGold;
        public string StartDiceId;
        public int StartDiceCount;

        // 통에 담을 수 있는 최대 주사위 수
        public int MaxDiceCount;

        // 한 번의 굴림으로 이 골드 이상을 벌면 클리어
        public double ClearGold;

        public DicePriceSettings DicePrice;
        public MilestoneSettings Milestone;
        public GaugeSettings Gauge;
        public PerfectSettings Perfect;
        public GenesisSettings Genesis;

        // 배속 선택지 (x1, x2, ...)
        public double[] SpeedOptions;

        // 빠른 굴림/자동 굴림 때 통이 자동으로 흔들리는 시간(초)
        public double QuickShakeSeconds;

        // 이 시간 안에 정착하지 못한 주사위는 강제 정지(초)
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

            if (Perfect == null || Perfect.WindowSeconds <= 0 || Perfect.GoldMult <= 0)
            {
                errors.Add("BalanceTable.Perfect: WindowSeconds, GoldMult는 0보다 커야 한다.");
            }

            if (Genesis == null || Genesis.MaxGainPerRoll < 0)
            {
                errors.Add("BalanceTable.Genesis.MaxGainPerRoll은 0 이상이어야 한다.");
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

    // n개째(현재 보유 n개) 주사위 가격 = Base × 10^(ExponentScale × n^CountPower)
    [Serializable]
    public sealed class DicePriceSettings
    {
        public double Base;
        public double ExponentScale;
        public double CountPower;
    }

    // 보유 Interval개마다 배율이 곱해진다. k번째 배율 = FirstMult + MultStep × (k - 1)
    [Serializable]
    public sealed class MilestoneSettings
    {
        public int Interval;
        public double FirstMult;
        public double MultStep;
    }

    // 게이지 값은 1.0 = 100%. 토스 세기 배율 = TossPowerBase + TossPowerScale × 게이지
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

    // Min 이상 Max 미만이면 이 등급(마지막 등급은 Max 포함). CancelBelow 미만은 굴림 취소. GoldMult는 이번 굴림 전체 배율
    [Serializable]
    public sealed class GaugeGrade
    {
        public string Id;
        public double Min;
        public double Max;
        public double GoldMult;
    }

    // 착지 후 WindowSeconds 안에 클릭하면 그 주사위 골드 × GoldMult
    [Serializable]
    public sealed class PerfectSettings
    {
        public double WindowSeconds;
        public double GoldMult;
    }

    // 0이면 상한 없음 (기획서 18절: 재시뮬레이션 후 확정)
    [Serializable]
    public sealed class GenesisSettings
    {
        public int MaxGainPerRoll;
    }
}
