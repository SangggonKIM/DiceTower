using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 새 씬을 검은 막으로 가려 두었다가 가운데 둥근 구멍을 키워 연다. 씬이 바뀌어도 남는 오브젝트에 둔다.
    public sealed class SceneOpeningView : MonoBehaviour
    {
        [SerializeField] private RawImage _curtain;
        [SerializeField] private SfxData _openSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private GraphicShaderValue _openness;
        private ISfxPlayer _sfxPlayer;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        private void Awake()
        {
            _openness = new GraphicShaderValue(_curtain, "_Openness");
            _curtain.enabled = false;
        }

        private void OnDestroy()
        {
            _openness.Dispose();
        }

        public void CoverScreen()
        {
            _openness.Set(0f);
            _curtain.enabled = true;
        }

        public void OpenScreen()
        {
            SceneOpenTimings timings = _syncTimings.SceneOpen;
            // 소리가 타격까지 점점 커지므로 원도 점점 빠르게 벌어진다.
            DOTween.Sequence()
                .AppendInterval(timings.BlackSeconds)
                .Append(_openness.Animate(0f, 1f, timings.OpenSeconds).SetEase(Ease.InQuad))
                .InsertSfx(timings.BlackSeconds + timings.OpenSeconds, _sfxPlayer, _openSfx)
                .SetUpdate(true)
                .SetLink(gameObject)
                .OnComplete(() => _curtain.enabled = false);
        }
    }
}
