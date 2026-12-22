namespace Game.Ingame
{
    public interface IDiceTubDiagnostics
    {
        int DieCount { get; }

        int AwakeDieCount { get; }

        double AverageStepMilliseconds { get; }
    }
}
