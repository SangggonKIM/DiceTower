using System;
using UnityEngine;

namespace Game.Ingame
{
    // 희귀도 하나의 재질과 뒤에 깔리는 후광.
    [Serializable]
    public sealed class DiceGlow
    {
        [Tooltip("DiceTable의 Rarity.")]
        [SerializeField] private string _rarity;
        [SerializeField] private Material _diceMaterial;
        [SerializeField] private Material _haloMaterial;
        [Tooltip("0이면 후광을 그리지 않는다. 수백 개가 되는 흔한 주사위는 0으로 둔다.")]
        [SerializeField, Range(0f, 1f)] private float _haloAlpha;

        public string Rarity
        {
            get { return _rarity; }
        }

        public Material DiceMaterial
        {
            get { return _diceMaterial; }
        }

        public Material HaloMaterial
        {
            get { return _haloMaterial; }
        }

        public float HaloAlpha
        {
            get { return _haloAlpha; }
        }
    }
}
