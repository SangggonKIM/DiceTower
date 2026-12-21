namespace Game.Network
{
    public sealed class AuthSession
    {
        public AuthSession(string playerId, string username)
        {
            PlayerId = playerId;
            Username = username;
        }

        public string PlayerId { get; }

        public string Username { get; }
    }
}
