using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 로딩 화면은 뜨자마자 소리를 낸다. 로그인 화면에 있는 동안 클립을 풀어 두어 첫 소리가 늦지 않게 한다.
    public sealed class LoadingSfxPreloader : MonoBehaviour
    {
        [SerializeField] private LoadingShowSfxData[] _showSfx;
        [SerializeField] private SfxData[] _screenSfx;

        private void Start()
        {
            foreach (LoadingShowSfxData showSfx in _showSfx)
            {
                showSfx.LoadClips();
            }

            foreach (SfxData sfx in _screenSfx)
            {
                sfx.LoadClips();
            }
        }
    }
}
