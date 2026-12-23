namespace Game.Ingame
{
    // RollFlow가 굴림 단계에 맞춰 판정 창을 열고 닫는다.
    public interface IPerfectCatchWindows
    {
        bool HasOpenWindow { get; }

        void BeginRoll(int dieCount);

        void OpenWindow(int dieIndex);

        void Advance(float deltaTime);

        void EndRoll();
    }
}
