using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 셰이더 값 하나를 화면에서 움직인다. 머티리얼 에셋이 바뀌지 않도록 복사본을 만들어 쓴다.
    public sealed class GraphicShaderValue : IDisposable
    {
        private readonly Material _material;
        private readonly int _propertyId;

        public GraphicShaderValue(Graphic graphic, string propertyName)
        {
            _propertyId = Shader.PropertyToID(propertyName);
            _material = new Material(graphic.material);
            graphic.material = _material;
        }

        public void Set(float value)
        {
            _material.SetFloat(_propertyId, value);
        }

        public Tween Animate(float from, float to, float seconds)
        {
            return ValueTween.Create(from, to, seconds, Set);
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_material); // allow-instantiate
        }
    }
}
