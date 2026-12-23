using System.Collections.Generic;
using Game.Common;
using Game.Core;
using Game.Data;
using UnityEngine;

namespace Game.Ingame
{
    // 물리 바디마다 GameObject를 두지 않고, 풀링한 스프라이트를 매 프레임 바디 위치로 옮긴다.
    public sealed class DiceTubRenderer : ViewBase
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

        private readonly List<DiceSpriteView> _dieViews = new List<DiceSpriteView>();
        private readonly Dictionary<string, Color> _tintByDiceId = new Dictionary<string, Color>();
        private readonly List<PendingFaceFlip> _pendingFlips = new List<PendingFaceFlip>();

        private ComponentPool<DiceSpriteView> _dieViewPool;
        private IDiceTubPoses _poses;
        private IRollFlowEvents _rollEvents;
        private IFloatingTextSpawner _floatingTextSpawner;
        private float _spriteWorldSize;

        public void Construct(IDiceTubPoses poses, IRollFlowEvents rollEvents, IFloatingTextSpawner floatingTextSpawner)
        {
            _poses = poses;
            _rollEvents = rollEvents;
            _floatingTextSpawner = floatingTextSpawner;
            _dieViewPool = new ComponentPool<DiceSpriteView>(_dieViewPrefab, _dieViewRoot);
            _spriteWorldSize = _faceSprites[HiddenFaceIndex].bounds.size.x;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDiceLineupChanged += ApplyLineup;
            _rollEvents.OnDieRevealed += RevealFace;
            _rollEvents.OnDieFaceRaised += ShowRaisedFace;
            _rollEvents.OnPhaseChanged += HideFacesWhileShaking;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDiceLineupChanged -= ApplyLineup;
            _rollEvents.OnDieRevealed -= RevealFace;
            _rollEvents.OnDieFaceRaised -= ShowRaisedFace;
            _rollEvents.OnPhaseChanged -= HideFacesWhileShaking;
        }

        private void LateUpdate()
        {
            if (_poses == null)
            {
                return;
            }

            AdvanceFaceFlips(Time.deltaTime);
            int visibleCount = Mathf.Min(_dieViews.Count, _poses.DieCount);
            for (int dieIndex = 0; dieIndex < visibleCount; dieIndex++)
            {
                _dieViews[dieIndex].SetPose(_poses.GetDiePose(dieIndex), _spriteWorldSize);
            }
        }

        private void ApplyLineup(IReadOnlyList<DiceRow> lineup)
        {
            _pendingFlips.Clear();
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

            for (int dieIndex = 0; dieIndex < lineup.Count; dieIndex++)
            {
                _dieViews[dieIndex].SetTint(FindTint(lineup[dieIndex]));
            }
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
            foreach (DiceSpriteView dieView in _dieViews)
            {
                dieView.ShowFace(_faceSprites[HiddenFaceIndex]);
            }
        }

        // 새로 들어오는 주사위의 눈은 보이기만 하는 값이다. 점수에 쓰는 눈은 토스할 때 RollService가 정한다.
        private static int PickArrivalFace()
        {
            return Random.Range(LowestFace, HighestFace + 1);
        }

        private Color FindTint(DiceRow dice)
        {
            if (!_tintByDiceId.TryGetValue(dice.Id, out Color tint))
            {
                tint = ColorUtility.TryParseHtmlString(dice.Color, out Color parsed) ? parsed : Color.white;
                _tintByDiceId[dice.Id] = tint;
            }

            return tint;
        }
    }
}
