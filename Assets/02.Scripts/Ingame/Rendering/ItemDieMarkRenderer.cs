using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 19-4절 작은 발동: 아이템이 바꾼 주사위가 공개될 때 글자를 띄운다. 주사위가 수백 개라 한 굴림에 최대 MaxMarksPerRoll개만.
    public sealed class ItemDieMarkRenderer : ViewBase
    {
        private const int MaxMarksPerRoll = 30;
        private const float TextHeightAboveDieFactor = 0.9f;
        private const string FlipSuffix = "!";
        private const string WildLabel = "W";
        private const string MultiplierPrefix = "x";

        [SerializeField] private Color _flipColor = new Color(1f, 0.85f, 0.2f);
        [SerializeField] private Color _wildColor = new Color(0.7f, 0.35f, 1f);
        [SerializeField] private Color _diamondColor = new Color(0.45f, 0.9f, 1f);
        [SerializeField] private Color _rouletteColor = new Color(1f, 0.25f, 0.25f);

        private IRollFlowEvents _rollEvents;
        private RollService _rollService;
        private IDiceTubPoses _poses;
        private IFloatingTextSpawner _floatingTextSpawner;

        private ItemRollBonus _rollBonus;
        private int _shownMarkCount;

        public void Construct(IRollFlowEvents rollEvents, RollService rollService, IDiceTubPoses poses, IFloatingTextSpawner floatingTextSpawner)
        {
            _rollEvents = rollEvents;
            _rollService = rollService;
            _poses = poses;
            _floatingTextSpawner = floatingTextSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollService.OnRollItemsPlanned += ResetForRoll;
            _rollEvents.OnDieRevealed += ShowDieMark;
        }

        protected override void Unsubscribe()
        {
            _rollService.OnRollItemsPlanned -= ResetForRoll;
            _rollEvents.OnDieRevealed -= ShowDieMark;
        }

        private void ResetForRoll(ItemRollBonus bonus)
        {
            _rollBonus = bonus;
            _shownMarkCount = 0;
        }

        private void ShowDieMark(int dieIndex, RolledDie rolledDie)
        {
            if (_rollBonus == null || _shownMarkCount >= MaxMarksPerRoll)
            {
                return;
            }

            if ((rolledDie.ItemMarks & DieItemMarks.Diamond) != 0)
            {
                ShowText(dieIndex, FormatMultiplier(_rollBonus.Items.RandomDiceGold.Value), _diamondColor);
            }
            else if (rolledDie.Face == _rollBonus.RouletteFace)
            {
                ShowText(dieIndex, FormatMultiplier(_rollBonus.Items.RouletteFaceGold.Value), _rouletteColor);
            }
            else if ((rolledDie.ItemMarks & DieItemMarks.Wild) != 0)
            {
                ShowText(dieIndex, WildLabel, _wildColor);
            }
            else if ((rolledDie.ItemMarks & DieItemMarks.FaceFlipped) != 0)
            {
                ShowText(dieIndex, (int)_rollBonus.Items.FaceFlip.Value + FlipSuffix, _flipColor);
            }
        }

        private static string FormatMultiplier(double multiplier)
        {
            return MultiplierPrefix + NumberFormatter.FormatMultiplier(multiplier);
        }

        private void ShowText(int dieIndex, string label, Color color)
        {
            _shownMarkCount++;
            DiePose pose = _poses.GetDiePose(dieIndex);
            _floatingTextSpawner.ShowText(label, color, pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor));
        }
    }
}
