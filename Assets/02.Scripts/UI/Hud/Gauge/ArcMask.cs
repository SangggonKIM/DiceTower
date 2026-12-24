using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 반원 그림에서 보일 각도만 남긴다(PixelArc 셰이더). 왼쪽 끝이 0도, 오른쪽 끝이 180도다.
    public sealed class ArcMask : IDisposable
    {
        private static readonly int FromTurnId = Shader.PropertyToID("_FromTurn");
        private static readonly int ToTurnId = Shader.PropertyToID("_ToTurn");

        private readonly Material _material;

        // 각도가 그림마다 달라서 공용 재질을 복사해 쓴다.
        public ArcMask(Material source, params Graphic[] graphics)
        {
            _material = new Material(source);
            foreach (Graphic graphic in graphics)
            {
                graphic.material = _material;
            }
        }

        public void Show(float fromTurn, float toTurn)
        {
            _material.SetFloat(FromTurnId, fromTurn);
            _material.SetFloat(ToTurnId, toTurn);
        }

        public void Dispose()
        {
            UnityEngine.Object.Destroy(_material); // allow-instantiate: 직접 복사한 재질이라 직접 지운다
        }
    }
}
