using Game.Core;

namespace Game.Ingame
{
    public readonly struct PendingFaceFlip
    {
        public PendingFaceFlip(int dieIndex, RolledDie rolledDie, float remainingSeconds)
        {
            DieIndex = dieIndex;
            RolledDie = rolledDie;
            RemainingSeconds = remainingSeconds;
        }

        public int DieIndex { get; }

        public RolledDie RolledDie { get; }

        public float RemainingSeconds { get; }

        public bool IsDue
        {
            get { return RemainingSeconds <= 0f; }
        }

        public PendingFaceFlip ReplaceRolledDie(RolledDie rolledDie)
        {
            return new PendingFaceFlip(DieIndex, rolledDie, RemainingSeconds);
        }

        public PendingFaceFlip Advance(float deltaTime)
        {
            return new PendingFaceFlip(DieIndex, RolledDie, RemainingSeconds - deltaTime);
        }
    }
}
