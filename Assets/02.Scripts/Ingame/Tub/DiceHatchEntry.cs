using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

namespace Game.Ingame
{
    // 새로 생긴 주사위를 기다리게 했다가 좌우 골드 패널 밑 덮개에서 번갈아 떨어뜨려 통 안에 넣는다.
    // 통 천장보다 위에서는 다른 주사위·벽과 부딪히지 않도록 키네마틱으로 옮기고, 통 안에 들어온 순간 같은 속도의 다이내믹으로 바꾼다.
    public sealed class DiceHatchEntry : IDiceTubEntrance, IRollGate
    {
        private readonly DiceTubSettings _settings;
        private readonly DiceHatchSettings _hatch;
        private readonly Queue<int> _waitingIndices = new Queue<int>();
        private readonly List<HatchDrop> _drops = new List<HatchDrop>();
        private readonly FreeDiceRain _rain;
        private readonly FirstLandingSensor _landingSensor = new FirstLandingSensor();

        private float _spawnTimer;
        private float _closeTimer;
        private bool _isNextDropLeft = true;
        private bool _isAwaitingLanding;
        private float _fallGameSeconds;
        private float _realSecondsPerGameSecond = 1f;

        public DiceHatchEntry(DiceTubSettings settings, FreeDiceRain rain)
        {
            _rain = rain;
            _settings = settings;
            _hatch = settings.Hatch;
        }

        public event Action<bool> OnEntranceOpenChanged;

        public event Action<DiceArrival> OnDropStarted;

        public event Action<bool> OnFreeDiceLanded;

        public event Action<int> OnDieEntered;

        public bool IsEntranceOpen { get; private set; }

        public bool IsFreeDiceEntering { get; private set; }

        public bool IsRollBlocked
        {
            get { return IsEntranceOpen; }
        }

        public Vector2 WaitingPosition
        {
            get { return _hatch.WaitingPosition; }
        }

        public void Enqueue(int dieIndex)
        {
            _waitingIndices.Enqueue(dieIndex);
            _closeTimer = 0f;
            if (!IsEntranceOpen)
            {
                _spawnTimer = -_hatch.HatchSeconds;
                SetEntranceOpen(true);
            }
        }

        // 방금 Enqueue한 주사위 diceCount개를 간격 규칙 대신 두 묶음으로 쏟아지게 한다.
        public void BeginFreeDiceRain(int diceCount)
        {
            _rain.Begin(diceCount);
            IsFreeDiceEntering = true;
            _landingSensor.Clear();
            _isAwaitingLanding = true;
            _fallGameSeconds = 0f;
        }

        public void AdvanceRealTime(float gameDeltaTime, float realDeltaTime)
        {
            _rain.AdvanceClock(realDeltaTime);
            if (gameDeltaTime > 0f)
            {
                _realSecondsPerGameSecond = realDeltaTime / gameDeltaTime;
            }
        }

        public void DropDiceFrom(int dieCount)
        {
            _drops.RemoveAll(drop => drop.DieIndex >= dieCount);
            int waitingCount = _waitingIndices.Count;
            for (int order = 0; order < waitingCount; order++)
            {
                int dieIndex = _waitingIndices.Dequeue();
                if (dieIndex < dieCount)
                {
                    _waitingIndices.Enqueue(dieIndex);
                }
            }
        }

        public void Advance(float deltaTime, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            if (!IsEntranceOpen)
            {
                return;
            }

            SenseFreeDiceLanding(deltaTime, bodies);
            AdvanceDrops(deltaTime, bodies, dieSize);
            StartDueDrops(deltaTime, bodies, dieSize);
            CloseWhenEmpty(deltaTime);
        }

        public void FinishAll(IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            while (_waitingIndices.Count > 0)
            {
                _drops.Add(CreateNextDrop());
            }

            foreach (HatchDrop drop in _drops)
            {
                ReleaseIntoTub(bodies[drop.DieIndex], drop, dieSize);
            }

            _drops.Clear();
            if (IsEntranceOpen)
            {
                SetEntranceOpen(false);
            }
        }

        private void AdvanceDrops(float deltaTime, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            for (int dropIndex = _drops.Count - 1; dropIndex >= 0; dropIndex--)
            {
                HatchDrop drop = _drops[dropIndex];
                drop.Progress += deltaTime / _hatch.FallSeconds;
                _drops[dropIndex] = drop;
                if (drop.Progress < 1f)
                {
                    PlaceWhileFalling(bodies[drop.DieIndex], drop, dieSize);
                    continue;
                }

                _drops.RemoveAt(dropIndex);
                ReleaseIntoTub(bodies[drop.DieIndex], drop, dieSize);
                if (_isAwaitingLanding)
                {
                    _landingSensor.Watch(drop.DieIndex, bodies[drop.DieIndex]);
                }

                OnDieEntered?.Invoke(drop.DieIndex);
            }
        }

        private void StartDueDrops(float deltaTime, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            _spawnTimer += deltaTime;
            while (_rain.IsRaining && _waitingIndices.Count > 0 && _spawnTimer >= 0f && _rain.IsNextDieDue())
            {
                StartNextDrop(DiceArrival.FreeDiceRain, bodies, dieSize);
                _rain.MarkDieStarted();
            }

            if (_rain.IsRaining)
            {
                _spawnTimer = Mathf.Min(_spawnTimer, 0f);
                return;
            }

            while (_waitingIndices.Count > 0 && _spawnTimer >= 0f)
            {
                StartNextDrop(DiceArrival.Purchase, bodies, dieSize);
                _spawnTimer -= CalculateSpawnInterval();
            }
        }

        private void StartNextDrop(DiceArrival arrival, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            HatchDrop drop = CreateNextDrop();
            _drops.Add(drop);
            PlaceWhileFalling(bodies[drop.DieIndex], drop, dieSize);
            OnDropStarted?.Invoke(arrival);
        }

        private HatchDrop CreateNextDrop()
        {
            var drop = new HatchDrop(_waitingIndices.Dequeue(), _hatch.RollDropPosition(_isNextDropLeft), _hatch.RollEntrySpin());
            _isNextDropLeft = !_isNextDropLeft;
            return drop;
        }

        private void SenseFreeDiceLanding(float deltaTime, IReadOnlyList<PhysicsBody> bodies)
        {
            if (!_isAwaitingLanding || _spawnTimer < 0f)
            {
                return;
            }

            _fallGameSeconds += deltaTime;
            if (!_landingSensor.SenseLanding(bodies) && !_rain.IsLandingOverdue)
            {
                return;
            }

            _isAwaitingLanding = false;
            _landingSensor.Clear();
            _rain.MarkLanded(_fallGameSeconds * _realSecondsPerGameSecond);
            OnFreeDiceLanded?.Invoke(_rain.HasSecondWave);
        }

        private float CalculateSpawnInterval()
        {
            float rainInterval = _hatch.MaxEntrySeconds / Mathf.Max(1, _waitingIndices.Count + 1);
            return Mathf.Min(_hatch.EntryIntervalSeconds, rainInterval);
        }

        private void CloseWhenEmpty(float deltaTime)
        {
            if (_waitingIndices.Count > 0 || _drops.Count > 0 || _isAwaitingLanding)
            {
                _closeTimer = 0f;
                return;
            }

            _closeTimer += deltaTime;
            if (_closeTimer > _hatch.CloseDelaySeconds)
            {
                SetEntranceOpen(false);
            }
        }

        private void SetEntranceOpen(bool isOpen)
        {
            IsEntranceOpen = isOpen;
            if (!isOpen)
            {
                _rain.Cancel();
                IsFreeDiceEntering = false;
                _isAwaitingLanding = false;
            }

            OnEntranceOpenChanged?.Invoke(isOpen);
        }

        // 덮개 바로 위(패널 뒤)에서 시작해야 주사위가 허공에서 생겨나는 것처럼 보이지 않는다.
        private static Vector2 FindDropStart(HatchDrop drop, float dieSize)
        {
            return drop.HatchPosition + (Vector2.up * dieSize);
        }

        private Vector2 FindDropEnd(HatchDrop drop, float dieSize)
        {
            float radius = dieSize * _settings.ColliderRadiusPerSize;
            return new Vector2(drop.HatchPosition.x, _settings.TubShape.CeilingY - radius);
        }

        // 자유 낙하처럼 진행도를 제곱해 떨어뜨린다.
        private void PlaceWhileFalling(PhysicsBody body, HatchDrop drop, float dieSize)
        {
            body.position = Vector2.Lerp(FindDropStart(drop, dieSize), FindDropEnd(drop, dieSize), drop.Progress * drop.Progress);
            body.rotation = new PhysicsRotate(drop.Spin * drop.Progress * _hatch.FallSeconds);
        }

        private void ReleaseIntoTub(PhysicsBody body, HatchDrop drop, float dieSize)
        {
            Vector2 end = FindDropEnd(drop, dieSize);
            // 제곱으로 떨어진 거리의 마지막 순간 속도. 통에 들어서며 속도가 튀지 않게 이어 준다.
            float fallSpeed = 2f * (FindDropStart(drop, dieSize).y - end.y) / _hatch.FallSeconds;
            float inwardDirection = Mathf.Sign(_settings.TubShape.CenterX - end.x);
            body.type = PhysicsBody.BodyType.Dynamic;
            body.position = end;
            body.ApplyMassFromShapes();
            body.linearVelocity = new Vector2(inwardDirection * _hatch.RollEntryInwardSpeed(), -fallSpeed);
            body.angularVelocity = drop.Spin;
            body.awake = true;
        }

        private struct HatchDrop
        {
            public HatchDrop(int dieIndex, Vector2 hatchPosition, float spin)
            {
                DieIndex = dieIndex;
                HatchPosition = hatchPosition;
                Spin = spin;
                Progress = 0f;
            }

            public int DieIndex { get; }

            public Vector2 HatchPosition { get; }

            public float Spin { get; }

            public float Progress { get; set; }
        }
    }
}
