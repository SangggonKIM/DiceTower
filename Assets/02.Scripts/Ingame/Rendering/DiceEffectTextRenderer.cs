using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 7절 주사위 효과 글자: Explosive로 오른 눈은 "+1", Genesis는 착지할 때 "+N DICE"(오른 눈은 "+1 DICE").
    public sealed class DiceEffectTextRenderer : ViewBase
    {
        private const string PlusPrefix = "+";
        private const string DiceSuffix = " DICE";
        private const float TextHeightAboveDieFactor = 0.9f;

        [SerializeField] private Color _explosiveColor = new Color(1f, 0.17f, 0.84f);
        [SerializeField] private Color _genesisColor = new Color(1f, 0.77f, 0f);

        private IRollFlowEvents _rollEvents;
        private IDiceTubPoses _poses;
        private IFloatingTextSpawner _floatingTextSpawner;

        public void Construct(IRollFlowEvents rollEvents, IDiceTubPoses poses, IFloatingTextSpawner floatingTextSpawner)
        {
            _rollEvents = rollEvents;
            _poses = poses;
            _floatingTextSpawner = floatingTextSpawner;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDieRevealed += ShowGenesisGain;
            _rollEvents.OnDieFaceRaised += ShowFaceRaise;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDieRevealed -= ShowGenesisGain;
            _rollEvents.OnDieFaceRaised -= ShowFaceRaise;
        }

        private static bool IsGenesis(RolledDie rolledDie)
        {
            return rolledDie.Dice.Effect == DiceEffects.Genesis;
        }

        private void ShowGenesisGain(int dieIndex, RolledDie rolledDie)
        {
            if (IsGenesis(rolledDie))
            {
                ShowText(dieIndex, PlusPrefix + rolledDie.Face + DiceSuffix, _genesisColor);
            }
        }

        private void ShowFaceRaise(DieFaceChange change)
        {
            string amountLabel = PlusPrefix + change.RaisedAmount;
            if (change.IsRevealed && IsGenesis(change.RolledDie))
            {
                ShowText(change.DieIndex, amountLabel + DiceSuffix, _genesisColor);
                return;
            }

            ShowText(change.DieIndex, amountLabel, _explosiveColor);
        }

        private void ShowText(int dieIndex, string label, Color color)
        {
            DiePose pose = _poses.GetDiePose(dieIndex);
            _floatingTextSpawner.ShowText(label, color, pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor));
        }
    }
}
