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

        [SerializeField] private DiceSpriteView _dieViewPrefab;
        [SerializeField] private Transform _dieViewRoot;

        // 0번은 눈이 보이지 않는 빈 면(공중), 1~6번은 눈 1~6.
        [SerializeField] private Sprite[] _faceSprites;

        // 선물 상자로 포장된 주사위 모습. 주사위 면보다 픽셀 단위가 커서(Pixels Per Unit) 같은 크기 비율로 그리면 약 1.3배로 보인다.
        [SerializeField] private Sprite _giftBoxSprite;

        [Header("움직임")]
        [SerializeField] private DiceJellySettings _jelly = new DiceJellySettings();
        [SerializeField] private DiceIdleWave _idleWave = new DiceIdleWave();

        private readonly List<DiceSpriteView> _dieViews = new List<DiceSpriteView>();
        private readonly DiceLineupLooks _lineupLooks = new DiceLineupLooks();
        private readonly HashSet<int> _wrappedDieIndices = new HashSet<int>();
        private readonly DiePopMotion _popMotion = new DiePopMotion();

        private DiceJellyMotion _jellyMotion;
        private ComponentPool<DiceSpriteView> _dieViewPool;
        private IDiceTubPoses _poses;
        private IRollFlowEvents _rollEvents;
        private IGiftBoxEvents _giftBoxes;
        private float _spriteWorldSize;

        public void Construct(IDiceTubPoses poses, IRollFlowEvents rollEvents, IGiftBoxEvents giftBoxes)
        {
            _giftBoxes = giftBoxes;
            _jellyMotion = new DiceJellyMotion(_jelly);
            _poses = poses;
            _rollEvents = rollEvents;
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
            _lineupLooks.HoldPrevious(dieIndex);
            ApplyLook(dieIndex);
        }

        public void ShowCurrentLook(int dieIndex)
        {
            _lineupLooks.Release(dieIndex);
            ApplyLook(dieIndex);
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDiceLineupChanged += ApplyLineup;
            _rollEvents.OnDieRevealed += RevealFace;
            _rollEvents.OnLuckySixLanded += ShowLuckySix;
            _rollEvents.OnLuckySixTossed += HideFaceWhileFlying;
            _rollEvents.OnDieFaceRaised += ShowRaisedFace;
            _rollEvents.OnPhaseChanged += HideFacesWhileShaking;
            _giftBoxes.OnWrappedDiceChanged += RefreshGiftWraps;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDiceLineupChanged -= ApplyLineup;
            _rollEvents.OnDieRevealed -= RevealFace;
            _rollEvents.OnLuckySixLanded -= ShowLuckySix;
            _rollEvents.OnLuckySixTossed -= HideFaceWhileFlying;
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

            if (_rollEvents.Phase == RollPhase.Idle)
            {
                _idleWave.Advance(Time.deltaTime, _poses, this);
            }

            _popMotion.Advance(Time.deltaTime);
            int visibleCount = Mathf.Min(_dieViews.Count, _poses.DieCount);
            for (int dieIndex = 0; dieIndex < visibleCount; dieIndex++)
            {
                DiePose pose = _poses.GetDiePose(dieIndex);
                Vector2 stretch = _jellyMotion.Advance(dieIndex, pose, Time.deltaTime);
                _dieViews[dieIndex].SetPose(_popMotion.ApplyTo(dieIndex, pose), _spriteWorldSize, stretch);
            }
        }

        private void ApplyLineup(IReadOnlyList<DiceRow> lineup)
        {
            _popMotion.Clear();
            _jellyMotion.Clear();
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

            _lineupLooks.Apply(lineup);
            _wrappedDieIndices.Clear();
            for (int dieIndex = 0; dieIndex < lineup.Count; dieIndex++)
            {
                ApplyLook(dieIndex);
            }

            RefreshGiftWraps();
        }

        private void ApplyLook(int dieIndex)
        {
            if (dieIndex < _dieViews.Count && !_wrappedDieIndices.Contains(dieIndex))
            {
                _dieViews[dieIndex].ShowLook(_lineupLooks.LookOf(dieIndex));
            }
        }

        // 포장이 풀린 주사위(상자가 열림)는 원래 색으로 돌려 놓고, 눈은 공개될 때 보인다.
        private void RefreshGiftWraps()
        {
            foreach (int dieIndex in _wrappedDieIndices)
            {
                if (!Contains(_giftBoxes.WrappedDieIndices, dieIndex) && dieIndex < _dieViews.Count)
                {
                    _dieViews[dieIndex].ShowLook(_lineupLooks.LookOf(dieIndex));
                    _dieViews[dieIndex].ShowFace(_faceSprites[HiddenFaceIndex]);
                }
            }

            _wrappedDieIndices.Clear();
            foreach (int dieIndex in _giftBoxes.WrappedDieIndices)
            {
                if (dieIndex < _dieViews.Count)
                {
                    _wrappedDieIndices.Add(dieIndex);
                    _dieViews[dieIndex].ShowLook(DieLook.Wrapped);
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

        private void RevealFace(int dieIndex, RolledDie rolledDie)
        {
            _dieViews[dieIndex].SetRaised(false);
            _dieViews[dieIndex].ShowFace(_faceSprites[rolledDie.Face]);
        }

        private void ShowLuckySix(int dieIndex, RolledDie rolledDie)
        {
            _dieViews[dieIndex].SetRaised(true);
            _dieViews[dieIndex].ShowFace(_faceSprites[LuckySixFace]);
        }

        private void HideFaceWhileFlying(int dieIndex)
        {
            _dieViews[dieIndex].ShowFace(_faceSprites[HiddenFaceIndex]);
        }

        private void ShowRaisedFace(DieFaceChange change)
        {
            if (change.IsRevealed)
            {
                _dieViews[change.DieIndex].ShowFace(_faceSprites[change.RolledDie.Face]);
            }
        }

        private void HideFacesWhileShaking(RollPhase phase)
        {
            _idleWave.Restart();
            if (phase != RollPhase.Charging && phase != RollPhase.Shaking)
            {
                return;
            }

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
