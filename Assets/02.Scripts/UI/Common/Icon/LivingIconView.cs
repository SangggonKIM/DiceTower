using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 아이콘에 움직임과 빛을 얹는다. 칸 튐, 카드 뒤집기, 교체 때 떨어짐이 Transform을 쓰고 있어서 메시만 움직인다.
    // 머티리얼을 나눠 쓰도록 아이콘마다 다른 값은 정점에 싣는다: uv0.zw = 반짝임 위치·빛 방향, uv1 = 빛 색·글로우 세기.
    [RequireComponent(typeof(Image))]
    public sealed class LivingIconView : BaseMeshEffect
    {
        private const float NoSheen = -1f;
        private const float GlowMarginTexels = 4f;
        private const float LongestPhaseSeconds = 10f;
        private const int QuadVertexCount = 4;
        private const int OppositeCornerIndex = 2;

        [SerializeField] private IconLookTable _looks;

        private IconLook _look;
        private float _phaseSeconds;
        private float _flareTime = float.NegativeInfinity;
        private int _shownFrame;

        public Color LightColor
        {
            get { return _look == null ? Color.white : _look.LightColor; }
        }

        public void Wake(Sprite icon)
        {
            IconLook look = _looks.FindLook(icon);
            if (look == _look)
            {
                return;
            }

            _look = look;
            _phaseSeconds = Random.Range(0f, LongestPhaseSeconds);
            graphic.SetVerticesDirty();
        }

        public void Sleep()
        {
            _look = null;
            graphic.SetVerticesDirty();
        }

        public void Flare()
        {
            _flareTime = Time.unscaledTime;
        }

        public override void ModifyMesh(VertexHelper mesh)
        {
            if (_look == null || mesh.currentVertCount != QuadVertexCount)
            {
                return;
            }

            float awakeSeconds = Time.unscaledTime + _phaseSeconds;
            IconPose pose = _look.Motion.PoseAt(awakeSeconds);
            float lightAngle = (awakeSeconds / _looks.LightLapSeconds * Mathf.PI * 2f) - (pose.Angle * Mathf.Deg2Rad);
            Color lightColor = QualitySettings.activeColorSpace == ColorSpace.Linear ? _look.LightColor.linear : _look.LightColor;
            float glow = _looks.CalculateGlow(awakeSeconds, Time.unscaledTime - _flareTime);
            var light = new Vector4(lightColor.r, lightColor.g, lightColor.b, glow);
            float sheen = CalculateSheen(awakeSeconds);

            UIVertex vertex = default;
            mesh.PopulateUIVertex(ref vertex, 0);
            Vector2 lowCorner = vertex.position;
            Vector2 lowUv = vertex.uv0;
            mesh.PopulateUIVertex(ref vertex, OppositeCornerIndex);
            Vector2 size = (Vector2)vertex.position - lowCorner;
            Vector2 uvSize = (Vector2)vertex.uv0 - lowUv;
            Vector2 texelSize = size / _look.Icon.rect.size;
            Vector2 margin = new Vector2(GlowMarginTexels, GlowMarginTexels) / _look.Icon.rect.size;

            for (int vertexIndex = 0; vertexIndex < QuadVertexCount; vertexIndex++)
            {
                mesh.PopulateUIVertex(ref vertex, vertexIndex);
                Vector2 corner = ((Vector2)vertex.position - lowCorner) / size;
                corner += (corner - new Vector2(0.5f, 0.5f)) * 2f * margin;
                Vector2 uv = lowUv + (corner * uvSize);
                vertex.position = lowCorner + PlaceCorner(corner, size, texelSize, pose);
                vertex.uv0 = new Vector4(uv.x, uv.y, sheen, lightAngle);
                vertex.uv1 = light;
                mesh.SetUIVertex(vertex, vertexIndex);
            }
        }

        private void Update()
        {
            if (_look == null)
            {
                return;
            }

            int frame = Mathf.FloorToInt(Time.unscaledTime * _looks.FramesPerSecond);
            if (frame != _shownFrame)
            {
                _shownFrame = frame;
                graphic.SetVerticesDirty();
            }
        }

        private Vector2 PlaceCorner(Vector2 corner, Vector2 size, Vector2 texelSize, IconPose pose)
        {
            Vector2 pivot = _look.Motion.Pivot;
            Vector2 fromPivot = (corner - pivot) * size * pose.Scale;
            Vector2 turned = Quaternion.Euler(0f, 0f, pose.Angle) * fromPivot;
            return (pivot * size) + turned + (pose.OffsetTexels * texelSize);
        }

        // 0~1이면 반짝임이 훑는 중. 빛이 터지면 바로 한 번 훑는다.
        private float CalculateSheen(float awakeSeconds)
        {
            float secondsSinceFlare = Time.unscaledTime - _flareTime;
            float sheenSeconds = secondsSinceFlare < _looks.SheenTravelSeconds
                ? secondsSinceFlare
                : Mathf.Repeat(awakeSeconds, _look.SheenIntervalSeconds);
            return sheenSeconds < _looks.SheenTravelSeconds ? sheenSeconds / _looks.SheenTravelSeconds : NoSheen;
        }
    }
}
