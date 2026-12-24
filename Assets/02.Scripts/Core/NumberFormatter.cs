using System;
using System.Globalization;

namespace Game.Core
{
    // 기획서 8·13절 표기: 1,000 이상은 3자리마다 영문 단위(K, M, B, T, Qa, Qi …)로 줄이고 유효숫자 3개만 보인다.
    public static class NumberFormatter
    {
        private const double ThousandStep = 1000d;
        private const int DigitsPerSuffix = 3;
        private const string TrimmedDecimalPattern = "0.##";
        private const double FloatingPointTolerance = 1e-12;
        private const double PercentScale = 100d;
        private const string PercentPattern = "0.0";

        private static readonly string[] SuffixesByThousandPower =
        {
            "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No",
        };

        // 1e33부터는 라틴어 수 이름을 줄여 잇는다: Dc(1e33), UDc(1e36), DDc(1e39) … Vg(1e63) … UCe(1e306). double의 끝까지 지수 표기가 나오지 않는다.
        private static readonly string[] UnitPrefixes = { "", "U", "D", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No" };
        private static readonly string[] TenSuffixes = { "Dc", "Vg", "Tg", "Qag", "Qig", "Sxg", "Spg", "Ocg", "Nog", "Ce" };

        public static string Format(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return value.ToString(CultureInfo.InvariantCulture);
            }

            string sign = value < 0 ? "-" : "";
            double magnitude = Math.Abs(value);
            if (magnitude < ThousandStep)
            {
                return sign + Math.Floor(magnitude).ToString(CultureInfo.InvariantCulture);
            }

            int thousandPower = (int)Math.Floor(Math.Log10(magnitude) / DigitsPerSuffix);
            double scaled = magnitude / Math.Pow(ThousandStep, thousandPower);
            return sign + TruncateToThreeSignificantDigits(scaled).ToString(TrimmedDecimalPattern, CultureInfo.InvariantCulture)
                + FindSuffix(thousandPower);
        }

        private static string FindSuffix(int thousandPower)
        {
            if (thousandPower < SuffixesByThousandPower.Length)
            {
                return SuffixesByThousandPower[thousandPower];
            }

            int powerBeyondNamed = thousandPower - SuffixesByThousandPower.Length;
            return UnitPrefixes[powerBeyondNamed % UnitPrefixes.Length] + TenSuffixes[powerBeyondNamed / UnitPrefixes.Length];
        }

        // 배율(x2.5, +0.25 등)은 1,000 미만에서 소수 둘째 자리까지 보여야 해서 정수로 버리지 않는다.
        public static string FormatMultiplier(double multiplier)
        {
            if (Math.Abs(multiplier) < ThousandStep)
            {
                return multiplier.ToString(TrimmedDecimalPattern, CultureInfo.InvariantCulture);
            }

            return Format(multiplier);
        }

        public static string FormatPercent(double ratio)
        {
            return (ratio * PercentScale).ToString(PercentPattern, CultureInfo.InvariantCulture) + "%";
        }

        // 반올림하면 999.9K가 1000K로 보이므로 버림으로 자른다.
        // 큰 수를 나누면 100이 99.99999…로 나오므로, 버리기 전에 부동소수 오차만큼 보정한다.
        private static double TruncateToThreeSignificantDigits(double scaled)
        {
            int decimalPlaces = scaled >= 100 ? 0 : scaled >= 10 ? 1 : 2;
            double decimalScale = Math.Pow(10, decimalPlaces);
            return Math.Floor(scaled * decimalScale * (1 + FloatingPointTolerance)) / decimalScale;
        }
    }
}
