namespace Game.Ingame
{
    public interface IPerfectCatchInput
    {
        // 훑기(isSweep)는 PERFECT만 인정하고 EARLY/LATE는 알리지 않는다.
        PerfectCatchResult TryCatchDie(int dieIndex, bool isSweep);
    }
}
