namespace Game.UI
{
    // 선택지 한 자리. 카드 그림이 있는 증강은 그림 카드로, 없는 증강은 기존 카드로 보인다.
    public sealed class AugmentChoiceSlot
    {
        private readonly AugmentCardView _iconCard;
        private readonly AugmentPictureCardView _pictureCard;
        private readonly AugmentCardArtData _artData;

        public AugmentChoiceSlot(AugmentCardView iconCard, AugmentPictureCardView pictureCard, AugmentCardArtData artData)
        {
            _iconCard = iconCard;
            _pictureCard = pictureCard;
            _artData = artData;
        }

        public bool HasPicture { get; private set; }

        public AugmentPictureCardView PictureCard
        {
            get { return _pictureCard; }
        }

        public void Render(OfferedAugment offered)
        {
            HasPicture = _artData.TryFindArt(offered.Augment.Id, out AugmentCardArt art);
            _iconCard.gameObject.SetActive(!HasPicture);
            _pictureCard.gameObject.SetActive(HasPicture);
            if (HasPicture)
            {
                _pictureCard.RenderFaceDown(offered, art);
            }
            else
            {
                _iconCard.Render(offered.Augment, offered.Icon, offered.StackCount, true);
            }
        }

        public void Hide()
        {
            HasPicture = false;
            _iconCard.gameObject.SetActive(false);
            _pictureCard.gameObject.SetActive(false);
        }
    }
}
