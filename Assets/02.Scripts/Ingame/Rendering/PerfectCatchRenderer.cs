using System.Collections.Generic;
using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 5-2 연출: 눈이 공개되면 노란 링이 주사위 쪽으로 줄어들고, 잡으면 금색 모서리가 이번 굴림 동안 남는다.
    // PERFECT(연속 수)/EARLY/LATE 글자를 주사위 위에 띄운다.
    public sealed class PerfectCatchRenderer : ViewBase
    {
        private const float RingStartSizeFactor = 2.6f;
        private const float RingEndSizeFactor = 1.1f;
        private const float TextHeightAboveDieFactor = 0.9f;
        private const int FirstStreak = 1;
        private const string PerfectLabel = "PERFECT";
        private const string StreakPrefix = " x";
        private const string EarlyLabel = "EARLY";
        private const string LateLabel = "LATE";

        [SerializeField] private DieMarkerView _ringPrefab;
        [SerializeField] private DieMarkerView _caughtMarkPrefab;
        [SerializeField] private Transform _markerRoot;
        [SerializeField] private Color _perfectColor = new Color(1f, 0.9f, 0f);
        [SerializeField] private Color _missColor = new Color(0.7f, 0.7f, 0.75f);

        private readonly Dictionary<int, DieMarkerView> _ringsByDie = new Dictionary<int, DieMarkerView>();
        private readonly Dictionary<int, DieMarkerView> _caughtMarksByDie = new Dictionary<int, DieMarkerView>();
        private readonly List<int> _dieIndexBuffer = new List<int>();

        private ComponentPool<DieMarkerView> _ringPool;
        private ComponentPool<DieMarkerView> _caughtMarkPool;
        private IPerfectCatchEvents _catchEvents;
        private IDiceTubPoses _poses;
        private IFloatingTextSpawner _floatingTextSpawner;

        public void Construct(IPerfectCatchEvents catchEvents, IDiceTubPoses poses, IFloatingTextSpawner floatingTextSpawner)
        {
            _catchEvents = catchEvents;
            _poses = poses;
            _floatingTextSpawner = floatingTextSpawner;
            _ringPool = new ComponentPool<DieMarkerView>(_ringPrefab, _markerRoot);
            _caughtMarkPool = new ComponentPool<DieMarkerView>(_caughtMarkPrefab, _markerRoot);
            CompleteBinding();
        }

        protected override void Subscribe()
        {
            _catchEvents.OnWindowOpened += ShowShrinkingRing;
            _catchEvents.OnDieCaught += ShowCaughtDie;
            _catchEvents.OnCatchMissed += ShowMiss;
            _catchEvents.OnCatchesReset += ClearMarkers;
        }

        protected override void Unsubscribe()
        {
            _catchEvents.OnWindowOpened -= ShowShrinkingRing;
            _catchEvents.OnDieCaught -= ShowCaughtDie;
            _catchEvents.OnCatchMissed -= ShowMiss;
            _catchEvents.OnCatchesReset -= ClearMarkers;
        }

        private void LateUpdate()
        {
            if (_poses == null)
            {
                return;
            }

            FollowDice(_ringsByDie);
            FollowDice(_caughtMarksByDie);
        }

        private void FollowDice(Dictionary<int, DieMarkerView> markersByDie)
        {
            foreach (KeyValuePair<int, DieMarkerView> pair in markersByDie)
            {
                if (pair.Key < _poses.DieCount)
                {
                    pair.Value.FollowDie(_poses.GetDiePose(pair.Key), pair.Value.SpriteWorldSize);
                }
            }
        }

        private void ShowShrinkingRing(int dieIndex, float windowSeconds)
        {
            ReturnMarker(_ringsByDie, _ringPool, dieIndex);
            DieMarkerView ring = _ringPool.Rent();
            ring.SetSizeFactor(RingStartSizeFactor);
            ring.TweenSizeFactor(RingEndSizeFactor, windowSeconds)
                .OnComplete(() => ReturnMarker(_ringsByDie, _ringPool, dieIndex));
            _ringsByDie[dieIndex] = ring;
            ring.FollowDie(_poses.GetDiePose(dieIndex), ring.SpriteWorldSize);
        }

        private void ShowCaughtDie(int dieIndex, int streak)
        {
            ReturnMarker(_ringsByDie, _ringPool, dieIndex);
            if (!_caughtMarksByDie.ContainsKey(dieIndex))
            {
                DieMarkerView caughtMark = _caughtMarkPool.Rent();
                _caughtMarksByDie[dieIndex] = caughtMark;
                caughtMark.FollowDie(_poses.GetDiePose(dieIndex), caughtMark.SpriteWorldSize);
            }

            string label = streak > FirstStreak ? PerfectLabel + StreakPrefix + streak : PerfectLabel;
            _floatingTextSpawner.ShowText(label, _perfectColor, CalculateTextPosition(dieIndex));
        }

        private void ShowMiss(int dieIndex, PerfectCatchResult miss)
        {
            string label = miss == PerfectCatchResult.Early ? EarlyLabel : LateLabel;
            _floatingTextSpawner.ShowText(label, _missColor, CalculateTextPosition(dieIndex));
        }

        private Vector2 CalculateTextPosition(int dieIndex)
        {
            DiePose pose = _poses.GetDiePose(dieIndex);
            return pose.Position + (Vector2.up * pose.Size * TextHeightAboveDieFactor);
        }

        private void ClearMarkers()
        {
            ReturnAll(_ringsByDie, _ringPool);
            ReturnAll(_caughtMarksByDie, _caughtMarkPool);
        }

        private void ReturnAll(Dictionary<int, DieMarkerView> markersByDie, ComponentPool<DieMarkerView> pool)
        {
            _dieIndexBuffer.Clear();
            _dieIndexBuffer.AddRange(markersByDie.Keys);
            foreach (int dieIndex in _dieIndexBuffer)
            {
                ReturnMarker(markersByDie, pool, dieIndex);
            }
        }

        private static void ReturnMarker(Dictionary<int, DieMarkerView> markersByDie, ComponentPool<DieMarkerView> pool, int dieIndex)
        {
            if (markersByDie.TryGetValue(dieIndex, out DieMarkerView marker))
            {
                markersByDie.Remove(dieIndex);
                pool.Return(marker);
            }
        }
    }
}
