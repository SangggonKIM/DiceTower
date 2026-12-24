using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 테두리를 두른 전구들. 하나씩 Image로 두면 수십 개가 되므로 한 메시로 그리고, 켜짐과 꺼짐은 그림의 왼쪽·오른쪽 절반으로 나타낸다.
    // 순번은 왼쪽 위에서 시작해 시계 방향이다.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class BulbRingGraphic : MaskableGraphic
    {
        [Tooltip("왼쪽 절반이 켜진 전구, 오른쪽 절반이 꺼진 전구.")]
        [SerializeField] private Sprite _bulbSprite;
        [SerializeField, Min(1)] private int _horizontalCount = 18;
        [SerializeField, Min(1)] private int _verticalCount = 8;
        [Tooltip("이웃한 전구 사이의 거리(기준 해상도 px).")]
        [SerializeField, Min(1f)] private float _spacing = 18f;
        [Tooltip("판 가장자리에서 전구 가운데까지의 거리(기준 해상도 px).")]
        [SerializeField, Min(0f)] private float _edgeDistance = 7f;
        [Tooltip("그림 한 칸의 크기(기준 해상도 px).")]
        [SerializeField, Min(1f)] private float _cellSize = 2f;

        private bool[] _litStates = Array.Empty<bool>();

        public override Texture mainTexture
        {
            get { return _bulbSprite != null ? _bulbSprite.texture : base.mainTexture; }
        }

        public int BulbCount
        {
            get { return (_horizontalCount + _verticalCount) * 2; }
        }

        public void Light(Predicate<int> isLitAt)
        {
            EnsureStates();
            bool hasChanged = false;
            for (int bulbIndex = 0; bulbIndex < _litStates.Length; bulbIndex++)
            {
                bool isLit = isLitAt(bulbIndex);
                hasChanged |= _litStates[bulbIndex] != isLit;
                _litStates[bulbIndex] = isLit;
            }

            if (hasChanged)
            {
                SetVerticesDirty();
            }
        }

        // 왼쪽 끝이 0, 오른쪽 끝이 1.
        public float HorizontalRatioOf(int bulbIndex)
        {
            Rect rect = rectTransform.rect;
            return Mathf.InverseLerp(rect.xMin, rect.xMax, CenterOf(bulbIndex, rect).x);
        }

        protected override void OnPopulateMesh(VertexHelper vertexHelper)
        {
            vertexHelper.Clear();
            if (_bulbSprite == null)
            {
                return;
            }

            EnsureStates();
            Rect rect = rectTransform.rect;
            Rect uv = UvOf(_bulbSprite);
            Vector2 halfSize = new Vector2(_bulbSprite.rect.width * 0.5f, _bulbSprite.rect.height) * (_cellSize * 0.5f);
            for (int bulbIndex = 0; bulbIndex < _litStates.Length; bulbIndex++)
            {
                float uvLeft = _litStates[bulbIndex] ? uv.xMin : uv.center.x;
                var bulbUv = new Rect(uvLeft, uv.yMin, uv.width * 0.5f, uv.height);
                AddQuad(vertexHelper, CenterOf(bulbIndex, rect), halfSize, bulbUv);
            }
        }

        private void AddQuad(VertexHelper vertexHelper, Vector2 center, Vector2 halfSize, Rect uv)
        {
            int firstVertex = vertexHelper.currentVertCount;
            vertexHelper.AddVert(new Vector3(center.x - halfSize.x, center.y - halfSize.y), color, new Vector2(uv.xMin, uv.yMin));
            vertexHelper.AddVert(new Vector3(center.x - halfSize.x, center.y + halfSize.y), color, new Vector2(uv.xMin, uv.yMax));
            vertexHelper.AddVert(new Vector3(center.x + halfSize.x, center.y + halfSize.y), color, new Vector2(uv.xMax, uv.yMax));
            vertexHelper.AddVert(new Vector3(center.x + halfSize.x, center.y - halfSize.y), color, new Vector2(uv.xMax, uv.yMin));
            vertexHelper.AddTriangle(firstVertex, firstVertex + 1, firstVertex + 2);
            vertexHelper.AddTriangle(firstVertex + 2, firstVertex + 3, firstVertex);
        }

        private Vector2 CenterOf(int bulbIndex, Rect rect)
        {
            if (bulbIndex < _horizontalCount)
            {
                return new Vector2(rect.center.x + OffsetInRow(bulbIndex, _horizontalCount), rect.yMax - _edgeDistance);
            }

            bulbIndex -= _horizontalCount;
            if (bulbIndex < _verticalCount)
            {
                return new Vector2(rect.xMax - _edgeDistance, rect.center.y - OffsetInRow(bulbIndex, _verticalCount));
            }

            bulbIndex -= _verticalCount;
            if (bulbIndex < _horizontalCount)
            {
                return new Vector2(rect.center.x - OffsetInRow(bulbIndex, _horizontalCount), rect.yMin + _edgeDistance);
            }

            bulbIndex -= _horizontalCount;
            return new Vector2(rect.xMin + _edgeDistance, rect.center.y + OffsetInRow(bulbIndex, _verticalCount));
        }

        private float OffsetInRow(int order, int count)
        {
            return (order - ((count - 1) * 0.5f)) * _spacing;
        }

        private void EnsureStates()
        {
            if (_litStates.Length != BulbCount)
            {
                _litStates = new bool[BulbCount];
            }
        }

        private static Rect UvOf(Sprite sprite)
        {
            Rect pixels = sprite.textureRect;
            return new Rect(
                pixels.x / sprite.texture.width,
                pixels.y / sprite.texture.height,
                pixels.width / sprite.texture.width,
                pixels.height / sprite.texture.height);
        }
    }
}
