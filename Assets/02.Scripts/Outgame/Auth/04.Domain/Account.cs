namespace Game.Outgame.Auth
{
    public sealed class Account
    {
        internal Account(string email, string password)
        {
            Email = email;
            Password = password;
        }

        public string Email { get; }

        public string Password { get; }
    }
}
