namespace Game.Core
{
    public interface ISpecification<in T>
    {
        string ErrorMessage { get; }

        bool IsSatisfiedBy(T candidate);
    }
}
