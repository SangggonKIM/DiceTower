namespace Game.Network
{
    public sealed class AuthSession
    {
        public AuthSession(string playerId, string email)
        {
            PlayerId = playerId;
            Email = email;
        }

        public string PlayerId { get; }

        // 게스트는 빈 문자열.
        public string Email { get; }
    }
}
