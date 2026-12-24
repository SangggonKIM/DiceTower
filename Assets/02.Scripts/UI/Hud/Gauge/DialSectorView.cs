using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 게이지 판의 등급 칸 하나. 반원 전체 그림을 등급의 각도만큼 잘라 보인다.
    public sealed class DialSectorView : MonoBehaviour
    {
        [SerializeField] private string _gradeId;
        [SerializeField] private Image _dimImage;
        [SerializeField] private Image _litImage;
        [SerializeField] private PixelLabelView _mark;
        [SerializeField] private Material _arcMaterial;
        [Tooltip("칸 글자가 놓일, 중심에서의 거리(기준 해상도 px).")]
        [SerializeField] private float _markRadius = 114f;

        private ArcMask _arcMask;

        public string GradeId
        {
            get { return _gradeId; }
        }

        public void Place(float fromTurn, float toTurn, string mark, Color markColor)
        {
            _arcMask ??= new ArcMask(_arcMaterial, _dimImage, _litImage);
            _arcMask.Show(fromTurn, toTurn);
            float middleRadians = (180f - (fromTurn + toTurn) * 0.5f) * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Cos(middleRadians), Mathf.Sin(middleRadians));
            ((RectTransform)_mark.transform).anchoredPosition = PixelGrid.Snap(direction * _markRadius);
            _mark.Show(mark, markColor);
            SetLit(false);
        }

        public void SetLit(bool isLit)
        {
            _litImage.enabled = isLit;
        }

        private void OnDestroy()
        {
            _arcMask?.Dispose();
        }
    }
}
