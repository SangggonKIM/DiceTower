namespace Game.Ingame
{
    public interface IDiceTubPoses
    {
        int DieCount { get; }

        DiePose GetDiePose(int dieIndex);
    }
}
