using Game.Core;

namespace Game.Outgame.Auth
{
    // PlayFab 최소 길이(6자)보다 엄격하게 둬서 서버가 형식 오류로 거절하는 일이 없게 한다.
    public sealed class PasswordSpecification : ISpecification<string>
    {
        public const int MinLength = 8;
        public const int MaxLength = 30;

        public string ErrorMessage
        {
            get { return $"비밀번호는 {MinLength}~{MaxLength}자이며 영문과 숫자가 하나 이상씩 있어야 합니다."; }
        }

        public bool IsSatisfiedBy(string candidate)
        {
            if (candidate == null || candidate.Length < MinLength || candidate.Length > MaxLength)
            {
                return false;
            }

            return HasAsciiLetter(candidate) && HasAsciiDigit(candidate);
        }

        private static bool HasAsciiLetter(string text)
        {
            foreach (char character in text)
            {
                if ((character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z'))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasAsciiDigit(string text)
        {
            foreach (char character in text)
            {
                if (character >= '0' && character <= '9')
                {
                    return true;
                }
            }

            return false;
        }
    }
}
