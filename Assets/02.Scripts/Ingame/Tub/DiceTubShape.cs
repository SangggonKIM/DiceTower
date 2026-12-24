using System;
using UnityEngine;

namespace Game.Ingame
{
    // 통 안쪽 모양. 그림(tub_glass_front)의 유리벽 안쪽 선에 맞춘 값이라, 그림을 바꾸면 함께 고친다.
    [Serializable]
    public sealed class DiceTubShape
    {
        [SerializeField] private float _centerX = -0.09f;
        [SerializeField] private float _floorY = -4.98f;
        [SerializeField] private float _ceilingY = 2.55f;
        [SerializeField] private float _floorHalfWidth = 4.27f;
        [SerializeField] private float _ceilingHalfWidth = 5.22f;

        public float CenterX
        {
            get { return _centerX; }
        }

        public float FloorY
        {
            get { return _floorY; }
        }

        public float CeilingY
        {
            get { return _ceilingY; }
        }

        public float Height
        {
            get { return _ceilingY - _floorY; }
        }

        public Vector2 FloorLeft
        {
            get { return new Vector2(_centerX - _floorHalfWidth, _floorY); }
        }

        public Vector2 FloorRight
        {
            get { return new Vector2(_centerX + _floorHalfWidth, _floorY); }
        }

        public Vector2 CeilingLeft
        {
            get { return new Vector2(_centerX - _ceilingHalfWidth, _ceilingY); }
        }

        public Vector2 CeilingRight
        {
            get { return new Vector2(_centerX + _ceilingHalfWidth, _ceilingY); }
        }

        public float CalculateHalfWidthAt(float y)
        {
            return Mathf.Lerp(_floorHalfWidth, _ceilingHalfWidth, (y - _floorY) / Height);
        }
    }
}
