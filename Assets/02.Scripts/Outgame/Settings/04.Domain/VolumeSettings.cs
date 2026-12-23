namespace Game.Outgame.Settings
{
    // 기획서 20절 볼륨(0~1)과 음소거. 기기별 값이라 SaveData가 아니라 로컬에 둔다.
    public sealed class VolumeSettings
    {
        public VolumeSettings(float master, float bgm, float sfx, bool isMuted)
        {
            Master = master;
            Bgm = bgm;
            Sfx = sfx;
            IsMuted = isMuted;
        }

        public float Master { get; }

        public float Bgm { get; }

        public float Sfx { get; }

        // 음소거는 Master 값을 지우지 않아서, 풀면 이전 볼륨으로 돌아간다.
        public bool IsMuted { get; }

        public float GetVolume(VolumeChannel channel)
        {
            switch (channel)
            {
                case VolumeChannel.Master:
                    return Master;
                case VolumeChannel.Bgm:
                    return Bgm;
                default:
                    return Sfx;
            }
        }

        public VolumeSettings WithVolume(VolumeChannel channel, float volume)
        {
            return new VolumeSettings(
                channel == VolumeChannel.Master ? volume : Master,
                channel == VolumeChannel.Bgm ? volume : Bgm,
                channel == VolumeChannel.Sfx ? volume : Sfx,
                IsMuted);
        }

        public VolumeSettings WithMuted(bool isMuted)
        {
            return new VolumeSettings(Master, Bgm, Sfx, isMuted);
        }
    }
}
