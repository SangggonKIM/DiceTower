namespace Game.Common
{
    // SfxData가 정한 볼륨·피치에 곱해서 재생 순간의 세기와 음높이를 바꾼다.
    public readonly struct SfxShape
    {
        public static readonly SfxShape Original = new SfxShape(1f, 1f);

        public SfxShape(float volumeScale, float pitchScale)
        {
            VolumeScale = volumeScale;
            PitchScale = pitchScale;
        }

        public float VolumeScale { get; }

        public float PitchScale { get; }
    }
}
