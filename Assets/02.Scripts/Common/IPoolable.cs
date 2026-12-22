namespace Game.Common
{
    public interface IPoolable
    {
        void OnRentFromPool();

        void OnReturnToPool();
    }
}
