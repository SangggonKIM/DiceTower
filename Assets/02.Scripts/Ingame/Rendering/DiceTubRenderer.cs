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

        [SerializeField] private DiceSpriteView _dieViewPrefab;
        [SerializeField] private Transform _dieViewRoot;

        // 0번은 눈이 보이지 않는 빈 면(공중), 1~6번은 눈 1~6.
        [SerializeField] private Sprite[] _faceSprites;

        private readonly List<DiceSpriteView> _dieViews = new List<DiceSpriteView>();
        private readonly Dictionary<string, Color> _tintByDiceId = new Dictionary<string, Color>();

        private ComponentPool<DiceSpriteView> _dieViewPool;
        private IDiceTubPoses _poses;
        private IRollFlowEvents _rollEvents;
        private float _spriteWorldSize;

        public void Construct(IDiceTubPoses poses, IRollFlowEvents rollEvents)
        {
            _poses = poses;
            _rollEvents = rollEvents;
            _dieViewPool = new ComponentPool<DiceSpriteView>(_dieViewPrefab, _dieViewRoot);
            _spriteWorldSize = _faceSprites[HiddenFaceIndex].bounds.size.x;
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _rollEvents.OnDiceLineupChanged += ApplyLineup;
            _rollEvents.OnDieRevealed += RevealFace;
            _rollEvents.OnPhaseChanged += HideFacesWhileShaking;
        }

        protected override void Unsubscribe()
        {
            _rollEvents.OnDiceLineupChanged -= ApplyLineup;
            _rollEvents.OnDieRevealed -= RevealFace;
            _rollEvents.OnPhaseChanged -= HideFacesWhileShaking;
        }

        private void LateUpdate()
        {
            if (_poses == null)
            {
                return;
            }

            int visibleCount = Mathf.Min(_dieViews.Count, _poses.DieCount);
            for (int dieIndex = 0; dieIndex < visibleCount; dieIndex++)
            {
                _dieViews[dieIndex].SetPose(_poses.GetDiePose(dieIndex), _spriteWorldSize);
            }
        }

        private void ApplyLineup(IReadOnlyList<DiceRow> lineup)
        {
            while (_dieViews.Count > lineup.Count)
            {
                int lastIndex = _dieViews.Count - 1;
                _dieViewPool.Return(_dieViews[lastIndex]);
                _dieViews.RemoveAt(lastIndex);
            }

            while (_dieViews.Count < lineup.Count)
            {
                DiceSpriteView dieView = _dieViewPool.Rent();
                dieView.ShowFace(_faceSprites[HiddenFaceIndex]);
                _dieViews.Add(dieView);
            }

            for (int dieIndex = 0; dieIndex < lineup.Count; dieIndex++)
            {
                _dieViews[dieIndex].SetTint(FindTint(lineup[dieIndex]));
            }
        }

        private void RevealFace(int dieIndex, RolledDie rolledDie)
        {
            _dieViews[dieIndex].ShowFace(_faceSprites[rolledDie.Face]);
        }

        private void HideFacesWhileShaking(RollPhase phase)
        {
            if (phase != RollPhase.Charging && phase != RollPhase.Shaking)
            {
                return;
            }

            foreach (DiceSpriteView dieView in _dieViews)
            {
                dieView.ShowFace(_faceSprites[HiddenFaceIndex]);
            }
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
