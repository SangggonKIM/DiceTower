using System;
using Game.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 게이지의 룰렛 판. 게이지 값(0 ~ 최대)을 왼쪽 끝에서 오른쪽 끝까지 반 바퀴로 펴서 칸, 바늘, 전구를 그린다.
    public sealed class JackpotDialView : MonoBehaviour
    {
        private const float HalfTurn = 180f;
        private const float UprightTurn = 90f;

        [SerializeField] private DialSectorView[] _sectors = Array.Empty<DialSectorView>();
        [SerializeField] private RectTransform _needle;
        [SerializeField] private Image _needleImage;
        [SerializeField] private Image _halo;
        [SerializeField] private Image _brightRim;
        [SerializeField] private Image _litBulbs;
        [Tooltip("테두리를 도는 불빛.")]
        [SerializeField] private Image _glaringBulbs;
        [SerializeField, Range(5f, 90f)] private float _chaseDegrees = 34f;
        [SerializeField] private Material _bulbArcMaterial;
        [Tooltip("gauge_bulbs_on에 그려진 전구 수.")]
        [SerializeField, Min(1)] private int _bulbCount = 19;

        private ArcMask _bulbMask;
        private ArcMask _chaseMask;
        private double _maxGaugeValue;

        public static float LastTurn
        {
            get { return HalfTurn; }
        }

        public void PlaceSectors(GaugeSettings gauge, Func<GaugeGrade, GaugeGradeLook> findLook, Func<GaugeGrade, string> writeMark)
        {
            _maxGaugeValue = gauge.MaxValue;
            _bulbMask ??= new ArcMask(_bulbArcMaterial, _litBulbs);
            _chaseMask ??= new ArcMask(_bulbArcMaterial, _glaringBulbs);
            _glaringBulbs.enabled = false;
            for (int gradeIndex = 0; gradeIndex < gauge.Grades.Length; gradeIndex++)
            {
                GaugeGrade grade = gauge.Grades[gradeIndex];
                // 첫 등급 아래는 취소 구간이라 따로 칸을 두지 않고 첫 칸을 왼쪽 끝까지 늘린다.
                float fromTurn = gradeIndex == 0 ? 0f : ToTurn(grade.Min);
                FindSector(grade.Id).Place(fromTurn, ToTurn(grade.Max), writeMark(grade), findLook(grade).LabelColor);
            }
        }

        public void PointNeedle(float turn)
        {
            _needle.localRotation = Quaternion.Euler(0f, 0f, UprightTurn - turn);
        }

        public void LightBulbsUpTo(float turn)
        {
            float turnPerBulb = HalfTurn / _bulbCount;
            _bulbMask.Show(0f, Mathf.Floor(turn / turnPerBulb + 0.5f) * turnPerBulb);
        }

        // 0이면 모두 꺼지고 1이면 모두 켜진다.
        public void LightBulbsFromCenter(float progress)
        {
            float halfWidth = UprightTurn * progress;
            _bulbMask.Show(UprightTurn - halfWidth, UprightTurn + halfWidth);
        }

        public void ShowChasingLight(float progress)
        {
            _glaringBulbs.enabled = progress < 1f;
            float headTurn = progress * (HalfTurn + _chaseDegrees);
            _chaseMask.Show(headTurn - _chaseDegrees, headTurn);
        }

        public void HideChasingLight()
        {
            _glaringBulbs.enabled = false;
        }

        public void SetSectorLit(string gradeId, bool isLit)
        {
            FindSector(gradeId).SetLit(isLit);
        }

        public void LightGrade(GaugeGrade grade, GaugeGradeLook look)
        {
            foreach (DialSectorView sector in _sectors)
            {
                sector.SetLit(sector.GradeId == grade.Id);
            }

            _halo.color = look.HaloColor;
            _needleImage.color = look.NeedleColor;
            _brightRim.enabled = look.IsBright;
        }

        public float ToTurn(double gaugeValue)
        {
            return Mathf.Clamp01((float)(gaugeValue / _maxGaugeValue)) * HalfTurn;
        }

        private DialSectorView FindSector(string gradeId)
        {
            foreach (DialSectorView sector in _sectors)
            {
                if (sector.GradeId == gradeId)
                {
                    return sector;
                }
            }

            throw new InvalidOperationException($"게이지 판에 등급 {gradeId}의 칸이 없다.");
        }

        private void OnDestroy()
        {
            _bulbMask?.Dispose();
            _chaseMask?.Dispose();
        }
    }
}
