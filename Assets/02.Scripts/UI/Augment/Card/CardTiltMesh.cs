using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 카드를 원근이 있게 기울인다. 카메라가 직교라 Transform을 돌리면 폭만 줄어 보여서, 메시를 잘게 나눠 직접 투영한다.
    [RequireComponent(typeof(Image))]
    public sealed class CardTiltMesh : BaseMeshEffect
    {
        private const int QuadVertexCount = 4;
        private const int OppositeCornerIndex = 2;
        private const int ColumnCount = 8;
        private const int RowCount = 12;

        [Tooltip("보는 눈까지의 거리(캔버스 단위). 가까울수록 원근이 강하다.")]
        [SerializeField, Min(300f)] private float _viewDistance = 1100f;
        [Tooltip("셰이더가 가장자리를 부드럽게 그릴 여백(그림 픽셀).")]
        [SerializeField, Min(0f)] private float _marginPixels = 1f;

        private Vector2 _tiltDegrees;

        // x: 오른쪽이 멀어지는 각도, y: 위쪽이 멀어지는 각도.
        public void Tilt(Vector2 tiltDegrees)
        {
            if (_tiltDegrees == tiltDegrees)
            {
                return;
            }

            _tiltDegrees = tiltDegrees;
            graphic.SetVerticesDirty();
        }

        // 카드 위의 한 점(가운데가 0, 가장자리가 ±0.5)이 기울어진 뒤 놓이는 자리.
        public Vector2 PointOnCard(Vector2 fromCenter)
        {
            return Project(fromCenter * graphic.rectTransform.rect.size);
        }

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (!IsActive() || mesh.currentVertCount != QuadVertexCount)
            {
                return;
            }

            UIVertex vertex = default;
            mesh.PopulateUIVertex(ref vertex, 0);
            Vector2 lowCorner = vertex.position;
            Vector2 lowUv = vertex.uv0;
            mesh.PopulateUIVertex(ref vertex, OppositeCornerIndex);
            Vector2 size = (Vector2)vertex.position - lowCorner;
            Vector2 uvSize = (Vector2)vertex.uv0 - lowUv;
            vertex.uv1 = new Vector4(lowUv.x, lowUv.y, lowUv.x + uvSize.x, lowUv.y + uvSize.y);
            Vector2 margin = new Vector2(_marginPixels, _marginPixels) / ((Image)graphic).sprite.rect.size;

            mesh.Clear();
            for (int row = 0; row <= RowCount; row++)
            {
                for (int column = 0; column <= ColumnCount; column++)
                {
                    var corner = new Vector2((float)column / ColumnCount, (float)row / RowCount);
                    corner += ((corner * 2f) - Vector2.one) * margin;
                    vertex.position = lowCorner + (size * 0.5f) + Project((corner - (Vector2.one * 0.5f)) * size);
                    vertex.uv0 = lowUv + (corner * uvSize);
                    mesh.AddVert(vertex);
                }
            }

            AddTriangles(mesh);
        }

        private static void AddTriangles(VertexHelper mesh)
        {
            const int RowStride = ColumnCount + 1;
            for (int row = 0; row < RowCount; row++)
            {
                for (int column = 0; column < ColumnCount; column++)
                {
                    int corner = (row * RowStride) + column;
                    mesh.AddTriangle(corner, corner + RowStride, corner + RowStride + 1);
                    mesh.AddTriangle(corner, corner + RowStride + 1, corner + 1);
                }
            }
        }

        private Vector2 Project(Vector2 point)
        {
            Vector2 radians = _tiltDegrees * Mathf.Deg2Rad;
            float depth = point.x * Mathf.Sin(radians.x);
            float height = (point.y * Mathf.Cos(radians.y)) - (depth * Mathf.Sin(radians.y));
            depth = (point.y * Mathf.Sin(radians.y)) + (depth * Mathf.Cos(radians.y));
            float nearness = _viewDistance / (_viewDistance + depth);
            return new Vector2(point.x * Mathf.Cos(radians.x), height) * nearness;
        }
    }
}
