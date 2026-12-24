namespace Game.Common
{
    // SfxData가 정한 볼륨·피치에 곱해서 재생 순간의 세기와 음높이를 바꾼다.
    public readonly struct SfxShape
    {
        public static readonly SfxShape Original = new SfxShape(1f, 1f);

        public SfxShape(float volumeScale, float pitchScale)
            : this(volumeScale, pitchScale, false)
        {
        }

        private SfxShape(float volumeScale, float pitchScale, bool isPitchExact)
        {
            VolumeScale = volumeScale;
            PitchScale = pitchScale;
            IsPitchExact = isPitchExact;
        }

        public float VolumeScale { get; }

        public float PitchScale { get; }

        // true면 SfxData의 랜덤 피치를 쓰지 않는다. 음이 차례로 오르는 소리는 랜덤이 섞이면 순서가 뒤집혀 들린다.
        public bool IsPitchExact { get; }

        public static SfxShape AtPitch(float volumeScale, float pitchScale)
        {
            return new SfxShape(volumeScale, pitchScale, true);
        }

        public SfxShape ScaleVolume(float scale)
        {
            return new SfxShape(VolumeScale * scale, PitchScale, IsPitchExact);
        }
    }
}
