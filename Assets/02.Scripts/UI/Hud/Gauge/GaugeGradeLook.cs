using System;
using UnityEngine;

namespace Game.UI
{
    // 등급 하나가 게이지에서 어떻게 보이는지.
    [Serializable]
    public sealed class GaugeGradeLook
    {
        [SerializeField] private string _gradeId;
        [SerializeField] private string _plateLabel;
        [SerializeField] private Color _labelColor = Color.white;
        [Tooltip("판 둘레로 번지는 빛.")]
        [SerializeField] private Color _haloColor = Color.white;
        [SerializeField] private Color _needleColor = Color.white;
        [Tooltip("켜면 명판과 칸에 골드 배율을 쓴다.")]
        [SerializeField] private bool _hasMultiplier;
        [Tooltip("배율 대신 칸에 쓸 글자.")]
        [SerializeField] private string _sectorMark;
        [Tooltip("테두리와 명판이 밝은 그림으로 바뀐다.")]
        [SerializeField] private bool _isBright;
        [Tooltip("손을 뗐을 때의 결과 연출.")]
        [SerializeField] private GaugeResultMotion _resultMotion;

        public string GradeId
        {
            get { return _gradeId; }
        }

        public string PlateLabel
        {
            get { return _plateLabel; }
        }

        public Color LabelColor
        {
            get { return _labelColor; }
        }

        public Color HaloColor
        {
            get { return _haloColor; }
        }

        public Color NeedleColor
        {
            get { return _needleColor; }
        }

        public bool HasMultiplier
        {
            get { return _hasMultiplier; }
        }

        public string SectorMark
        {
            get { return _sectorMark; }
        }

        public GaugeResultMotion ResultMotion
        {
            get { return _resultMotion; }
        }

        public bool IsBright
        {
            get { return _isBright; }
        }
    }
}
