using Game.Core;

namespace Game.Outgame.Auth
{
    // 화면의 입력 즉시 검사와 로그인 직전 검사가 같은 규칙을 쓰도록 한 곳에 모은다.
    public sealed class AccountRules
    {
        private readonly ISpecification<string> _emailRule;
        private readonly ISpecification<string> _passwordRule;

        public AccountRules(ISpecification<string> emailRule, ISpecification<string> passwordRule)
        {
            _emailRule = emailRule;
            _passwordRule = passwordRule;
        }

        public string FindViolation(string email, string password)
        {
            if (!_emailRule.IsSatisfiedBy(email))
            {
                return _emailRule.ErrorMessage;
            }

            if (!_passwordRule.IsSatisfiedBy(password))
            {
                return _passwordRule.ErrorMessage;
            }

            return string.Empty;
        }

        public bool TryCreateAccount(string email, string password, out Account account, out string violation)
        {
            violation = FindViolation(email, password);
            if (violation.Length > 0)
            {
                account = null;
                return false;
            }

            account = new Account(NormalizeEmail(email), password);
            return true;
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
