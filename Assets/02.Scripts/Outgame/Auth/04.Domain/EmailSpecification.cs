using System.Text.RegularExpressions;
using Game.Core;

namespace Game.Outgame.Auth
{
    public sealed class EmailSpecification : ISpecification<string>
    {
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s.]+(\.[^@\s.]+)+$");

        public string ErrorMessage
        {
            get { return "이메일은 「이름@도메인.끝」 꼴이어야 합니다."; }
        }

        public bool IsSatisfiedBy(string candidate)
        {
            return candidate != null && EmailPattern.IsMatch(candidate.Trim());
        }
    }
}
