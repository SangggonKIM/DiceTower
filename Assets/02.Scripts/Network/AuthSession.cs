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

        public string Email { get; }
    }
}
