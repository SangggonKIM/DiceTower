using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class IrisWipeView : MonoBehaviour
    {
        [SerializeField] private RawImage _curtain;
        [SerializeField] private SfxData _irisSfx;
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

        public Sequence CreateCloseSequence()
        {
            Tween closing = _openness.Animate(1f, 0f, _syncTimings.LoginIris.CloseSeconds)
                .SetEase(Ease.InOutSine)
                .OnStart(() => _curtain.enabled = true);
            return DOTween.Sequence()
                .Append(closing)
                .InsertSfx(0f, _sfxPlayer, _irisSfx)
                .AppendInterval(_syncTimings.LoginIris.SilentSeconds);
        }
    }
}
