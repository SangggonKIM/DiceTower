using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 게이지 아래 명판. 배율이 없는 등급은 이름을 가운데에, 있으면 이름은 왼쪽 배율은 오른쪽에 쓴다.
    public sealed class GaugePlateView : MonoBehaviour
    {
        [SerializeField] private Image _brightPlate;
        [SerializeField] private PixelLabelView _centerLabel;
        [SerializeField] private PixelLabelView _leftLabel;
        [SerializeField] private PixelLabelView _rightLabel;
        [SerializeField] private Color _multiplierColor = new Color(1f, 0.85f, 0.3f);

        public Transform Multiplier
        {
            get { return _rightLabel.transform; }
        }

        public void ShowGrade(GaugeGradeLook look, string multiplier)
        {
            bool hasMultiplier = !string.IsNullOrEmpty(multiplier);
            _brightPlate.enabled = look.IsBright;
            _centerLabel.Show(hasMultiplier ? string.Empty : look.PlateLabel, look.LabelColor);
            _leftLabel.Show(hasMultiplier ? look.PlateLabel : string.Empty, look.LabelColor);
            _rightLabel.Show(hasMultiplier ? multiplier : string.Empty, _multiplierColor);
        }
    }
}
