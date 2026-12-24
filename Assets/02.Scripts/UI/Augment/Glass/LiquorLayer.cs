using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 술잔 그림 크기의 사각형에 수면 값을 실어 셰이더에 넘긴다. 얼음 뒤와 앞에 한 장씩 두어 잠긴 부분이 술빛으로 물든다.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LiquorLayer : MaskableGraphic
    {
        [Tooltip("얼음 앞을 덮는 장이면 켠다.")]
        [SerializeField] private bool _coversIce;

        private LiquorPose _pose;
        private float _flash;

        public void Show(LiquorPose pose, float flash)
        {
            _pose = pose;
            _flash = flash;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper mesh)
        {
            mesh.Clear();
            Rect rect = rectTransform.rect;
            AddCorner(mesh, rect, 0f, 0f);
            AddCorner(mesh, rect, 0f, 1f);
            AddCorner(mesh, rect, 1f, 1f);
            AddCorner(mesh, rect, 1f, 0f);
            mesh.AddTriangle(0, 1, 2);
            mesh.AddTriangle(2, 3, 0);
        }

        private void AddCorner(VertexHelper mesh, Rect rect, float right, float up)
        {
            UIVertex vertex = UIVertex.simpleVert;
            vertex.color = color;
            vertex.position = new Vector3(rect.x + (rect.width * right), rect.y + (rect.height * up));
            vertex.uv0 = new Vector4(rect.width * right, rect.height * up, _coversIce ? 1f : 0f, _flash);
            vertex.uv1 = new Vector4(_pose.Level, _pose.Tilt, _pose.Ripple, _pose.Phase);
            mesh.AddVert(vertex);
        }
    }
}
