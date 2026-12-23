using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.UI
{
    public sealed class AugmentSfxPresenter : ViewBase
    {
        [SerializeField] private SfxData _openSfx;
        [SerializeField] private SfxData _pickSfx;

        private ISfxPlayer _sfxPlayer;
        private IAugmentChoiceEvents _choiceEvents;
        private GameState _state;

        public void Construct(ISfxPlayer sfxPlayer, IAugmentChoiceEvents choiceEvents, GameState state)
        {
            _sfxPlayer = sfxPlayer;
            _choiceEvents = choiceEvents;
            _state = state;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _choiceEvents.OnOpened += PlayOpen;
            _state.OnAugmentAdded += PlayPick;
        }

        protected override void Unsubscribe()
        {
            _choiceEvents.OnOpened -= PlayOpen;
            _state.OnAugmentAdded -= PlayPick;
        }

        private void PlayOpen()
        {
            _sfxPlayer.PlaySfx(_openSfx);
        }

        private void PlayPick(string augmentId)
        {
            _sfxPlayer.PlaySfx(_pickSfx);
        }
    }
}
