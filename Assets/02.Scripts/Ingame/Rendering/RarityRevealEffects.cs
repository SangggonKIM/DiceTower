using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 7절 희귀도 입장(덮개에서 떨어짐)·공개(정착) 연출: 희귀할수록 파티클·흔들림·플래시·히트스톱이 커진다(Common은 없음).
    // 값은 프로토타입 rarityFx를 월드 유닛으로 옮긴 것(무대 1px = 0.012).
    public sealed class RarityRevealEffects : ViewBase
    {
        private const float NameHeightAboveDieFactor = 1.2f;

        [SerializeField] private RarityTextColorTable _textColors;
        [SerializeField]
        private RarityReveal[] _reveals =
        {
            new RarityReveal(Rarities.Uncommon, new FeelPulse(0f, 0f, true, 0f, new FeelBurst(true, Color.white, 6, 0.84f)), false, null),
            new RarityReveal(Rarities.Rare, new FeelPulse(0.048f, 0f, true, 0f, new FeelBurst(true, Color.white, 16, 1.56f)), true, null),
            new RarityReveal(
                Rarities.Epic,
                new FeelPulse(0.12f, 0.45f, true, 0.1f, new FeelBurst(true, Color.white, 45, 2.64f), new FeelBurst(false, Color.white, 15, 1.92f)),
                true,
                null),
            new RarityReveal(
                Rarities.Legendary,
                new FeelPulse(
                    0.18f,
                    0.9f,
                    false,
                    0.2f,
                    new FeelBurst(true, Color.white, 110, 3.84f),
                    new FeelBurst(false, new Color(1f, 0.17f, 0.84f), 40, 2.88f),
                    new FeelBurst(false, new Color(0f, 0.94f, 1f), 30, 2.4f)),
                true,
                "LEGENDARY!"),
        };

        private IRollFlowEvents _rollEvents;
        private IDiceTubEntrance _entrance;
        private IReadOnlyList<DiceRow> _lineup = new List<DiceRow>();
        private IDiceTubPoses _poses;
        private IGameFeel _gameFeel;
        private IParticleBurstSpawner _particleBurstSpawner;
        private IFloatingTextSpawner _floatingTextSpawner;
        private IScreenBanner _screenBanner;
        private ISfxPlayer _sfxPlayer;
        private ILightSweepSpawner _lightSweepSpawner;

        public void Construct(
            IRollFlowEvents rollEvents,
            IDiceTubEntrance entrance,
            IDiceTubPoses poses,
            IGameFeel gameFeel,
            IParticleBurstSpawner particleBurstSpawner,
            IFloatingTextSpawner floatingTextSpawner,
            IScreenBanner screenBanner,
            ISfxPlayer sfxPlayer,
            ILightSweepSpawner lightSweepSpawner)
        {
            _lightSweepSpawner = lightSweepSpawner;
            _sfxPlayer = sfxPlayer;
            _rollEvents = rollEvents;
            _entrance = entrance;
            _poses = poses;
            _gameFeel = gameFeel;
            _particleBurstSpawner = particleBurstSpawner;
            _floatingTextSpawner = floatingTextSpawner;
            _screenBanner = screenBanner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDieRevealed += PlayReveal;
            _rollEvents.OnDiceLineupChanged += KeepLineup;
            _entrance.OnDieEntered += PlayEntry;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDieRevealed -= PlayReveal;
            _rollEvents.OnDiceLineupChanged -= KeepLineup;
            _entrance.OnDieEntered -= PlayEntry;
        }

        private RarityReveal FindReveal(string rarity)
        {
            foreach (RarityReveal reveal in _reveals)
            {
                if (reveal.Rarity == rarity)
                {
                    return reveal;
                }
            }

            return null;
        }

        private void KeepLineup(IReadOnlyList<DiceRow> lineup)
        {
            _lineup = lineup;
        }

        private void PlayEntry(int dieIndex)
        {
            if (dieIndex < _lineup.Count)
            {
                PlayRarityPulse(dieIndex, _lineup[dieIndex]);
            }
        }

        private void PlayReveal(int dieIndex, RolledDie rolledDie)
        {
            PlayRarityPulse(dieIndex, rolledDie.Dice);
        }

        private Vector2 FindDiePosition(int dieIndex, Vector2 revealedPosition)
        {
            return dieIndex < _poses.DieCount ? _poses.GetDiePose(dieIndex).Position : revealedPosition;
        }

        private void PlayRarityPulse(int dieIndex, DiceRow dice)
        {
            RarityReveal reveal = FindReveal(dice.Rarity);
            if (reveal == null)
            {
                return;
            }

            if (reveal.Sfx != null)
            {
                _sfxPlayer.PlaySfxFromHit(reveal.Sfx);
            }

            DiePose pose = _poses.GetDiePose(dieIndex);
            Color diceColor = ColorUtility.TryParseHtmlString(dice.Color, out Color parsedColor) ? parsedColor : Color.white;
            reveal.Pulse.Play(_gameFeel, _particleBurstSpawner, pose.Position, diceColor);
            if (reveal.HasLightSweep)
            {
                _lightSweepSpawner.ShowSweep(() => FindDiePosition(dieIndex, pose.Position), pose.Size);
            }

            if (reveal.ShowsDiceName)
            {
                Vector2 namePosition = pose.Position + (Vector2.up * pose.Size * NameHeightAboveDieFactor);
                _floatingTextSpawner.ShowText(dice.Name.ToUpperInvariant(), _textColors.FindColor(dice.Rarity), namePosition);
            }

            if (reveal.HasBanner)
            {
                _screenBanner.ShowBanner(reveal.BannerText, _textColors.FindColor(dice.Rarity));
            }
        }
    }
}
