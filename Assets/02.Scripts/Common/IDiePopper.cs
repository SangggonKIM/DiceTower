namespace Game.Common
{
    public interface IDiePopper
    {
        // strength 1이 기본 튐 높이다.
        void PopDie(int dieIndex, float strength);
    }
}
