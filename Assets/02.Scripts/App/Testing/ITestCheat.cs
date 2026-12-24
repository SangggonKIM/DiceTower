namespace Game.App
{
    public interface ITestCheat
    {
        string Label { get; }

        void Apply(ITestGameSession session);
    }
}
