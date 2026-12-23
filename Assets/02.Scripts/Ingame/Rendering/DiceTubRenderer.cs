using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 물리 바디마다 GameObject를 두지 않고, 풀링한 스프라이트를 매 프레임 바디 위치로 옮긴다.
    public sealed class DiceTubRenderer : ViewBase, IDieVisibility, IDiePopper, IRankUpLook
    {
        private const int HiddenFaceIndex = 0;
        private const int LowestFace = 1;
        private const int HighestFace = 6;
        private const int LuckySixFace = 6;
        private const float LuckySixFlipDelaySeconds = 0.3f;
        private const string BonusPointsPrefix = "+";

        [SerializeField] private DiceSpriteView _dieViewPrefab;
        [SerializeField] private Transform _dieViewRoot;

        // 0번은 눈이 보이지 않는 빈 면(공중), 1~6번은 눈 1~6.
        [SerializeField] private Sprite[] _faceSprites;
        [SerializeField] private Color _luckySixTextColor = new Color(0.22f, 1f, 0.08f);

        // 선물 상자로 포장된 주사위 모습. 주사위 면보다 픽셀 단위가 커서(Pixels Per Unit) 같은 크기 비율로 그리면 약 1.3배로 보인다.
        [SerializeField] private Sprite _giftBoxSprite;

        private readonly List<DiceSpriteView> _dieViews = new List<DiceSpriteView>();
        private readonly List<PendingFaceFlip> _pendingFlips = new List<PendingFaceFlip>();
        private readonly DiceLineupTints _lineupTints = new DiceLineupTints();
        private readonly HashSet<int> _wrappedDieIndices = new HashSet<int>();
        private readonly DiePopMotion _popMotion = new DiePopMotion();

        private ComponentPool<DiceSpriteView> _dieViewPool;
        private IDiceTubPoses _poses;
        private IRollFlowEvents _rollEvents;
        private IFloatingTextSpawner _floatingTextSpawner;
        private IGiftBoxEvents _giftBoxes;
        private float _spriteWorldSize;

        public void Construct(IDiceTubPoses poses, IRollFlowEvents rollEvents, IFloatingTextSpawner floatingTextSpawner, IGiftBoxEvents giftBoxes)
        {
            _giftBoxes = giftBoxes;
            _poses = poses;
            _rollEvents = rollEvents;
            _floatingTextSpawner = floatingTextSpawner;
            _dieViewPool = new ComponentPool<DiceSpriteView>(_dieViewPrefab, _dieViewRoot);
            _spriteWorldSize = _faceSprites[HiddenFaceIndex].bounds.size.x;
            CompleteBinding();
        }

        public void HideDie(int dieIndex)
        {
            if (dieIndex < _dieViews.Count)
            {
                _dieViews[dieIndex].SetVisible(false);
            }
        }

        public void ShowDie(int dieIndex)
        {
            if (dieIndex < _dieViews.Count)
            {
                _dieViews[dieIndex].SetVisible(true);
            }
        }

        public void PopDie(int dieIndex, float strength)
        {
            _popMotion.Pop(dieIndex, strength);
        }

        public void HoldPreviousLook(int dieIndex)
        {
            _lineupTints.HoldPrevious(dieIndex);
            ApplyTint(dieIndex);
        }

        public void ShowCurrentLook(int dieIndex)
        {
            _lineupTints.Release(dieIndex);
            ApplyTint(dieIndex);
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDiceLineupChanged += ApplyLineup;
            _rollEvents.OnDieRevealed += RevealFace;
            _rollEvents.OnDieFaceRaised += ShowRaisedFace;
            _rollEvents.OnPhaseChanged += HideFacesWhileShaking;
            _giftBoxes.OnWrappedDiceChanged += RefreshGiftWraps;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDiceLineupChanged -= ApplyLineup;
            _rollEvents.OnDieRevealed -= RevealFace;
            _rollEvents.OnDieFaceRaised -= ShowRaisedFace;
            _rollEvents.OnPhaseChanged -= HideFacesWhileShaking;
            _giftBoxes.OnWrappedDiceChanged -= RefreshGiftWraps;
        }

        private void LateUpdate()
        {
            if (_poses == null)
            {
                return;
            }

            AdvanceFaceFlips(Time.deltaTime);
            _popMotion.Advance(Time.deltaTime);
            int visibleCount = Mathf.Min(_dieViews.Count, _poses.DieCount);
            for (int dieIndex = 0; dieIndex < visibleCount; dieIndex++)
            {
                _dieViews[dieIndex].SetPose(_popMotion.ApplyTo(dieIndex, _poses.GetDiePose(dieIndex)), _spriteWorldSize);
            }
        }

        private void ApplyLineup(IReadOnlyList<DiceRow> lineup)
        {
            _pendingFlips.Clear();
            _popMotion.Clear();
            while (_dieViews.Count > lineup.Count)
            {
                int lastIndex = _dieViews.Count - 1;
                _dieViewPool.Return(_dieViews[lastIndex]);
                _dieViews.RemoveAt(lastIndex);
            }

            while (_dieViews.Count < lineup.Count)
            {
                DiceSpriteView dieView = _dieViewPool.Rent();
                dieView.ShowFace(_faceSprites[PickArrivalFace()]);
                _dieViews.Add(dieView);
            }

            _lineupTints.Apply(lineup);
            _wrappedDieIndices.Clear();
            for (int dieIndex = 0; dieIndex < lineup.Count; dieIndex++)
            {
                ApplyTint(dieIndex);
            }

            RefreshGiftWraps();
        }

        private void ApplyTint(int dieIndex)
        {
            if (dieIndex < _dieViews.Count && !_wrappedDieIndices.Contains(dieIndex))
            {
                _dieViews[dieIndex].SetTint(_lineupTints.TintOf(dieIndex));
            }
        }

        // 포장이 풀린 주사위(상자가 열림)는 원래 색으로 돌려 놓고, 눈은 공개될 때 보인다.
        private void RefreshGiftWraps()
        {
            foreach (int dieIndex in _wrappedDieIndices)
            {
                if (!Contains(_giftBoxes.WrappedDieIndices, dieIndex) && dieIndex < _dieViews.Count)
                {
                    _dieViews[dieIndex].SetTint(_lineupTints.TintOf(dieIndex));
                    _dieViews[dieIndex].ShowFace(_faceSprites[HiddenFaceIndex]);
                }
            }

            _wrappedDieIndices.Clear();
            foreach (int dieIndex in _giftBoxes.WrappedDieIndices)
            {
                if (dieIndex < _dieViews.Count)
                {
                    _wrappedDieIndices.Add(dieIndex);
                    _dieViews[dieIndex].SetTint(Color.white);
                    _dieViews[dieIndex].ShowFace(_giftBoxSprite);
                }
            }
        }

        private static bool Contains(IReadOnlyList<int> dieIndices, int dieIndex)
        {
            foreach (int candidate in dieIndices)
            {
                if (candidate == dieIndex)
                {
                    return true;
                }
            }

            return false;
        }

        // LUCKY SIX로 다시 굴린 주사위는 먼저 6을 보여 주고, 잠깐 뒤 적립 점수를 띄우며 다시 굴린 눈으로 바꾼다.
        private void RevealFace(int dieIndex, RolledDie rolledDie)
        {
            if (!rolledDie.IsLuckySixRerolled)
            {
                _dieViews[dieIndex].ShowFace(_faceSprites[rolledDie.Face]);
                return;
            }

            _dieViews[dieIndex].ShowFace(_faceSprites[LuckySixFace]);
            _pendingFlips.Add(new PendingFaceFlip(dieIndex, rolledDie, LuckySixFlipDelaySeconds));
        }

        // LUCKY SIX 전환을 기다리는 주사위는 전환할 때 오른 눈을 보이도록 대기 항목만 바꾼다.
        private void ShowRaisedFace(DieFaceChange change)
        {
            if (!change.IsRevealed)
            {
                return;
            }

            for (int flipIndex = 0; flipIndex < _pendingFlips.Count; flipIndex++)
            {
                if (_pendingFlips[flipIndex].DieIndex == change.DieIndex)
                {
                    _pendingFlips[flipIndex] = _pendingFlips[flipIndex].ReplaceRolledDie(change.RolledDie);
                    return;
                }
            }

            _dieViews[change.DieIndex].ShowFace(_faceSprites[change.RolledDie.Face]);
        }

        private void AdvanceFaceFlips(float deltaTime)
        {
            for (int flipIndex = _pendingFlips.Count - 1; flipIndex >= 0; flipIndex--)
            {
                PendingFaceFlip flip = _pendingFlips[flipIndex].Advance(deltaTime);
                if (!flip.IsDue)
                {
                    _pendingFlips[flipIndex] = flip;
                    continue;
                }

                _pendingFlips.RemoveAt(flipIndex);
                ShowLuckySixFlip(flip);
            }
        }

        private void ShowLuckySixFlip(PendingFaceFlip flip)
        {
            _dieViews[flip.DieIndex].ShowFace(_faceSprites[flip.RolledDie.Face]);
            DiePose pose = _poses.GetDiePose(flip.DieIndex);
            string label = BonusPointsPrefix + NumberFormatter.Format(flip.RolledDie.BonusPoints);
            _floatingTextSpawner.ShowText(label, _luckySixTextColor, pose.Position + (Vector2.up * pose.Size));
        }

        private void HideFacesWhileShaking(RollPhase phase)
        {
            if (phase != RollPhase.Charging && phase != RollPhase.Shaking)
            {
                return;
            }

            _pendingFlips.Clear();
            for (int dieIndex = 0; dieIndex < _dieViews.Count; dieIndex++)
            {
                if (!_wrappedDieIndices.Contains(dieIndex))
                {
                    _dieViews[dieIndex].ShowFace(_faceSprites[HiddenFaceIndex]);
                }
            }
        }

        // 새로 들어오는 주사위의 눈은 보이기만 하는 값이다. 점수에 쓰는 눈은 토스할 때 RollService가 정한다.
        private static int PickArrivalFace()
        {
            return Random.Range(LowestFace, HighestFace + 1);
        }
    }
}
