using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class IrisWipeView : MonoBehaviour
    {
        private static readonly int OpennessId = Shader.PropertyToID("_Openness");

        [SerializeField] private RawImage _curtain;
        [SerializeField] private SfxData _irisSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;

        private Material _curtainMaterial;
        private ISfxPlayer _sfxPlayer;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        private void Awake()
        {
            _curtainMaterial = new Material(_curtain.material);
            _curtain.material = _curtainMaterial;
            _curtain.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(_curtainMaterial); // allow-instantiate
        }

        public Sequence CreateCloseSequence()
        {
            Tween closing = ValueTween.Create(1f, 0f, _syncTimings.LoginIris.CloseSeconds, openness => _curtainMaterial.SetFloat(OpennessId, openness))
                .SetEase(Ease.InOutSine)
                .OnStart(() => _curtain.enabled = true);
            return DOTween.Sequence()
                .Append(closing)
                .InsertSfx(0f, _sfxPlayer, _irisSfx)
                .AppendInterval(_syncTimings.LoginIris.SilentSeconds);
        }
    }
}
