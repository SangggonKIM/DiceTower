using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 그림 한 장으로 보이는 증강 카드. 설명은 그림을 가리지 않게 말풍선이 맡고, 무엇을 골랐는지는 AugmentHandView가 정한다.
    public sealed class AugmentPictureCardView : MonoBehaviour
    {
        private const float SwayPhaseStep = 0.37f;

        [SerializeField] private AugmentCardFaceView _face;
        [SerializeField] private CardPoseMotion _pose;
        [SerializeField] private CardTravelMotion _travel;
        [SerializeField] private CardNewBadgeView _newBadge;
        [SerializeField] private HoverArea _hoverArea;
        [SerializeField] private Button _button;

        private int _choiceIndex;
        private Action<int> _click;
        private Action _announceHover;

        public OfferedAugment Offered { get; private set; }

        public AugmentCardArt Art { get; private set; }

        public bool IsHovered
        {
            get { return _hoverArea.IsHovered; }
        }

        public RectTransform Area
        {
            get { return _hoverArea.Rect; }
        }

        public void Bind(int choiceIndex, Action<int> click, Action announceHover)
        {
            _choiceIndex = choiceIndex;
            _click = click;
            _announceHover = announceHover;
            _pose.SwayPhase = choiceIndex * SwayPhaseStep;
            _button.onClick.AddListener(Click);
            _hoverArea.OnHoverChanged += AnnounceHover;
        }

        public void RenderFaceDown(OfferedAugment offered, AugmentCardArt art)
        {
            Offered = offered;
            Art = art;
            _newBadge.Hide();
            _face.ShowBack(art);
            _travel.Settle();
            _pose.ResetPose();
        }

        public Sequence CreateDeal(Vector3 deckPosition)
        {
            return _travel.CreateDeal(deckPosition, RevealFront);
        }

        public void SettleFaceUp()
        {
            _travel.Settle();
            if (!_face.IsFrontShown)
            {
                RevealFront();
            }
        }

        public void AllowChoosing()
        {
            _pose.IsResponsive = true;
        }

        public void MarkChoice(bool isSelected, bool isDimmed)
        {
            _pose.IsSelected = isSelected;
            _pose.IsDimmed = isDimmed;
        }

        public Tween CreateClaim(Vector3 ownedPosition)
        {
            _pose.IsResponsive = false;
            _newBadge.Hide();
            return _travel.CreateClaim(ownedPosition);
        }

        public Tween CreateDismiss()
        {
            _pose.IsResponsive = false;
            return _travel.CreateDismiss();
        }

        private void RevealFront()
        {
            _face.ShowFront();
            if (Offered.IsNew)
            {
                _newBadge.Show();
            }
        }

        private void Click()
        {
            _click(_choiceIndex);
        }

        private void AnnounceHover()
        {
            _announceHover();
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveListener(Click);
            _hoverArea.OnHoverChanged -= AnnounceHover;
        }
    }
}
