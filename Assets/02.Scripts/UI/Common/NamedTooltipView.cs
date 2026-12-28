using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 이름과 설명을 보이는 말풍선. 어디에 뜨는지는 구체 말풍선이 정한다.
    public abstract class NamedTooltipView : MonoBehaviour
    {
        [SerializeField] private RectTransform _root;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;

        protected RectTransform Root
        {
            get { return _root; }
        }

        protected TMP_Text NameText
        {
            get { return _nameText; }
        }

        protected TMP_Text DescriptionText
        {
            get { return _descriptionText; }
        }

        public virtual void Hide()
        {
            _root.gameObject.SetActive(false);
        }

        protected void ShowText(string shownName, string description)
        {
            _nameText.text = shownName;
            _descriptionText.text = description;
            _root.gameObject.SetActive(true);
        }
    }
}
