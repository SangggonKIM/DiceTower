using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class IrisWipeView : MonoBehaviour
    {
        private static readonly int OpennessId = Shader.PropertyToID("_Openness");

        [SerializeField] private RawImage _curtain;
        [SerializeField] private float _closeSeconds = 1.3f;

        private Material _curtainMaterial;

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

        public Tween CreateCloseTween()
        {
            return ValueTween.Create(1f, 0f, _closeSeconds, openness => _curtainMaterial.SetFloat(OpennessId, openness))
                .SetEase(Ease.InOutSine)
                .OnStart(() => _curtain.enabled = true);
        }
    }
}
