using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    public sealed class GaugeSfx : MonoBehaviour
    {
        [Tooltip("충전 중 바늘이 다음 등급 칸으로 넘어갈 때.")]
        [SerializeField] private SfxData _sectorSfx;
        [SerializeField, Range(0f, 1f)] private float _sectorVolume = 0.3f;
        [SerializeField] private PitchLadderData _sectorLadder;
        [SerializeField] private SfxData _perfectReleaseSfx;
        [SerializeField] private SfxData _bulbsLightUpSfx;
        [Tooltip("두 번 튕기는 소리까지 들어 있어 첫 충돌에 한 번만 낸다.")]
        [SerializeField] private SfxData _tooHardSfx;
        [SerializeField] private SfxData _weakSfx;

        private ISfxPlayer _sfxPlayer;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void PlaySectorChange(int sectorIndex)
        {
            float pitchScale = _sectorLadder.ShapeAtStep(sectorIndex - 1).PitchScale;
            _sfxPlayer.PlaySfx(_sectorSfx, SfxData.ShapeAtVolume(_sectorSfx, _sectorVolume, pitchScale));
        }

        public void PlayPerfectRelease()
        {
            _sfxPlayer.PlaySfxFromHit(_perfectReleaseSfx);
        }

        public void PlayBulbsLightUp()
        {
            _sfxPlayer.PlaySfx(_bulbsLightUpSfx);
        }

        public void PlayWeakDrop()
        {
            _sfxPlayer.PlaySfx(_weakSfx);
        }

        public void InsertTooHardHit(Sequence sequence, float hitTime)
        {
            sequence.InsertSfx(hitTime, _sfxPlayer, _tooHardSfx);
        }
    }
}
