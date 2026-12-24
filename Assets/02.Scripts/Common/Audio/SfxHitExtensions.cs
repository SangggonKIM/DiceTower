using DG.Tweening;

namespace Game.Common
{
    // 소리의 타격(SfxData.HitSeconds)을 화면의 핵심 프레임에 맞춘다.
    public static class SfxHitExtensions
    {
        // 언제 일어날지 미리 알 수 없는 순간(물리 착지, 버튼)에 쓴다. 타격 앞부분을 건너뛰고 바로 낸다.
        public static void PlaySfxFromHit(this ISfxPlayer sfxPlayer, SfxData sfx)
        {
            sfxPlayer.PlaySfxFromHit(sfx, SfxShape.Original);
        }

        public static void PlaySfxFromHit(this ISfxPlayer sfxPlayer, SfxData sfx, SfxShape shape)
        {
            sfxPlayer.PlaySfx(sfx, shape, SfxSpan.From(SfxData.HitSecondsOf(sfx)));
        }

        // 시퀀스의 hitTime에 타격이 오도록 그만큼 먼저 재생을 예약한다. 시퀀스를 끊으면 예약도 함께 사라진다.
        public static Sequence InsertSfx(this Sequence sequence, float hitTime, ISfxPlayer sfxPlayer, SfxData sfx, SfxShape shape)
        {
            float startTime = hitTime - (SfxData.HitSecondsOf(sfx) / shape.PitchScale);
            if (startTime >= 0f)
            {
                return sequence.InsertCallback(startTime, () => sfxPlayer.PlaySfx(sfx, shape));
            }

            SfxSpan lateSpan = SfxSpan.From(-startTime * shape.PitchScale);
            return sequence.InsertCallback(0f, () => sfxPlayer.PlaySfx(sfx, shape, lateSpan));
        }

        public static Sequence InsertSfx(this Sequence sequence, float hitTime, ISfxPlayer sfxPlayer, SfxData sfx)
        {
            return sequence.InsertSfx(hitTime, sfxPlayer, sfx, SfxShape.Original);
        }
    }
}
