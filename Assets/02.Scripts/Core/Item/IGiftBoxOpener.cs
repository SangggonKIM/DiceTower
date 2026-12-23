namespace Game.Core
{
    public interface IGiftBoxOpener
    {
        // 포장된 주사위면 상자를 열고 true.
        bool TryOpenGift(int dieIndex);
    }
}
