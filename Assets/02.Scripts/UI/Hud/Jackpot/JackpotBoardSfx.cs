using Game.Common;
using UnityEngine;

namespace Game.UI
{
    public sealed class JackpotBoardSfx : MonoBehaviour
    {
        [SerializeField] private SfxData _newBestSfx;
        [SerializeField] private SfxData _bulbOnSfx;
        [Tooltip("새로 켜지는 전구마다 더해지는 피치 배율. 첫 전구는 1이다.")]
        [SerializeField, Min(0f)] private float _bulbPitchStep = 0.04f;
        [SerializeField, Range(1f, 3f)] private float _bulbMaxPitch = 1.6f;
        [Tooltip("테두리가 빨갛게 바뀌는 순간.")]
        [SerializeField] private SfxData _boardHotSfx;

        private ISfxPlayer _sfxPlayer;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void PlayNewBest()
        {
            _sfxPlayer.PlaySfx(_newBestSfx);
        }

        public void PlayBulbOn(int newBulbIndex)
        {
            _sfxPlayer.PlaySfx(_bulbOnSfx, SfxShape.AtPitch(1f, Mathf.Min(1f + (_bulbPitchStep * newBulbIndex), _bulbMaxPitch)));
        }

        public void PlayBoardHot()
        {
            _sfxPlayer.PlaySfx(_boardHotSfx);
        }
    }
}
