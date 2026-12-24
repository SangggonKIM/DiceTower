using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 마우스를 올린 강화의 전체 설명. 칸의 높이를 따라가되, 위쪽 간판을 가리지 않을 만큼만 올라간다.
    public sealed class UpgradeTooltipView : MonoBehaviour
    {
        [SerializeField] private RectTransform _root;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [Tooltip("말풍선 가운데가 올라갈 수 있는 가장 높은 곳(부모 기준 y).")]
        [SerializeField] private float _highestY = 300f;

        public void Show(string upgradeName, string description, Transform row)
        {
            _nameText.text = upgradeName;
            _descriptionText.text = description;
            _root.gameObject.SetActive(true);
            Vector3 localPosition = _root.localPosition;
            localPosition.y = Mathf.Round(Mathf.Min(_highestY, _root.parent.InverseTransformPoint(row.position).y));
            _root.localPosition = localPosition;
        }

        public void Hide()
        {
            _root.gameObject.SetActive(false);
        }
    }
}
