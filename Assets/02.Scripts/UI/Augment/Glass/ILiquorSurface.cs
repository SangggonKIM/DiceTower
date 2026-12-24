namespace Game.UI
{
    public interface ILiquorSurface
    {
        GlassShape Shape { get; }

        LiquorPose Pose { get; }

        // 얼음이 떨어졌을 때처럼 술을 출렁이게 한다. 세기는 0~1.
        void Splash(float strength);
    }
}
