using System;
using UnityEngine;

namespace Game.Common
{
    // 획득 카드 앞에 나오는 상자 뽑기 연출. 시각은 연출이 시작한 뒤부터 센다.
    [Serializable]
    public sealed class ItemDrawTimings
    {
        [Tooltip("상자가 바닥에 쿵 떨어지는 시각.")]
        [SerializeField, Min(0.05f)] private float _chestLandSeconds = 0.14f;
        [Tooltip("뚜껑이 터지고 빛줄기가 솟는 시각.")]
        [SerializeField, Min(0.1f)] private float _burstSeconds = 0.42f;
        [Tooltip("뚜껑이 터진 뒤 아이템 릴이 멈출 때까지.")]
        [SerializeField, Min(0.2f)] private float _reelSeconds = 0.85f;
        [Tooltip("고를 아이템이 둘일 때 다음 릴이 더 도는 시간.")]
        [SerializeField, Min(0f)] private float _nextReelSeconds = 0.2f;
        [Tooltip("카드가 펼쳐진 뒤 누를 수 있을 때까지. 연출을 건너뛴 클릭이 카드까지 고르지 않게 한다.")]
        [SerializeField, Min(0f)] private float _settleSeconds = 0.25f;
        [Tooltip("릴이 도는 동안 틱 소리가 올라가는 반음 수.")]
        [SerializeField, Range(0f, 19f)] private float _tickRiseSemitones = 12f;

        public float ChestLandSeconds
        {
            get { return _chestLandSeconds; }
        }

        public float BurstSeconds
        {
            get { return _burstSeconds; }
        }

        public float ReelSeconds
        {
            get { return _reelSeconds; }
        }

        public float NextReelSeconds
        {
            get { return _nextReelSeconds; }
        }

        public float SettleSeconds
        {
            get { return _settleSeconds; }
        }

        public SfxShape ShapeTickAt(float reelProgress)
        {
            return SfxShape.AtPitch(1f, Semitones.ConvertToPitchScale(_tickRiseSemitones * reelProgress));
        }
    }
}
