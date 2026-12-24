namespace Game.App
{
    public sealed class NewGameCheat : ITestCheat
    {
        public NewGameCheat(string label)
        {
            Label = label;
        }

        public string Label { get; }

        public void Apply(ITestGameSession session)
        {
            session.StartNewGame();
        }
    }
}
