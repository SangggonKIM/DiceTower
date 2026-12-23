using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;

namespace Game.Ingame
{
    // 새로 생긴 주사위를 기다리게 했다가 좌우 슈트로 번갈아 굴려 통 안에 넣는다.
    // 슈트 위에서는 다른 주사위·벽과 부딪히지 않도록 키네마틱으로 옮기고, 입구에서 다이내믹으로 바꿔 던진다.
    public sealed class DiceChuteEntry : IDiceTubEntrance, IRollGate
    {
        private const float RollingRadiusPerSize = 0.5f;

        private readonly DiceTubSettings _settings;
        private readonly DiceChuteSettings _chute;
        private readonly Queue<int> _waitingIndices = new Queue<int>();
        private readonly List<ChuteRide> _rides = new List<ChuteRide>();
        private readonly FreeDiceRain _rain;
        private readonly FirstLandingSensor _landingSensor = new FirstLandingSensor();

        private float _spawnTimer;
        private float _closeTimer;
        private bool _isNextRideLeft = true;
        private bool _isAwaitingLanding;
        private float _fallGameSeconds;
        private float _realSecondsPerGameSecond = 1f;

        public DiceChuteEntry(DiceTubSettings settings, FreeDiceRain rain)
        {
            _rain = rain;
            _settings = settings;
            _chute = settings.Chute;
        }

        public event Action<bool> OnEntranceOpenChanged;

        public event Action<DiceArrival> OnRideStarted;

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
            get { return _chute.WaitingPosition; }
        }

        public void Enqueue(int dieIndex)
        {
            _waitingIndices.Enqueue(dieIndex);
            _closeTimer = 0f;
            if (!IsEntranceOpen)
            {
                _spawnTimer = -_chute.LidSeconds;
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
            _rides.RemoveAll(ride => ride.DieIndex >= dieCount);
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
            AdvanceRides(deltaTime, bodies, dieSize);
            SpawnDueRides(deltaTime, bodies, dieSize);
            CloseWhenEmpty(deltaTime);
        }

        public void FinishAll(IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            while (_waitingIndices.Count > 0)
            {
                _rides.Add(new ChuteRide(_waitingIndices.Dequeue(), _isNextRideLeft));
                _isNextRideLeft = !_isNextRideLeft;
            }

            foreach (ChuteRide ride in _rides)
            {
                ReleaseIntoTub(bodies[ride.DieIndex], ride, dieSize);
            }

            _rides.Clear();
            if (IsEntranceOpen)
            {
                SetEntranceOpen(false);
            }
        }

        private void AdvanceRides(float deltaTime, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            for (int rideIndex = _rides.Count - 1; rideIndex >= 0; rideIndex--)
            {
                ChuteRide ride = _rides[rideIndex];
                ride.Progress += deltaTime / _chute.ChuteSeconds;
                _rides[rideIndex] = ride;
                if (ride.Progress < 1f)
                {
                    PlaceOnChute(bodies[ride.DieIndex], ride, dieSize);
                    continue;
                }

                _rides.RemoveAt(rideIndex);
                ReleaseIntoTub(bodies[ride.DieIndex], ride, dieSize);
                if (_isAwaitingLanding)
                {
                    _landingSensor.Watch(ride.DieIndex, bodies[ride.DieIndex]);
                }

                OnDieEntered?.Invoke(ride.DieIndex);
            }
        }

        private void SpawnDueRides(float deltaTime, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            _spawnTimer += deltaTime;
            while (_rain.IsRaining && _waitingIndices.Count > 0 && _spawnTimer >= 0f && _rain.IsNextDieDue())
            {
                StartNextRide(DiceArrival.FreeDiceRain, bodies, dieSize);
                _rain.MarkDieStarted();
            }

            if (_rain.IsRaining)
            {
                _spawnTimer = Mathf.Min(_spawnTimer, 0f);
                return;
            }

            while (_waitingIndices.Count > 0 && _spawnTimer >= 0f)
            {
                StartNextRide(DiceArrival.Purchase, bodies, dieSize);
                _spawnTimer -= CalculateSpawnInterval();
            }
        }

        private void StartNextRide(DiceArrival arrival, IReadOnlyList<PhysicsBody> bodies, float dieSize)
        {
            var ride = new ChuteRide(_waitingIndices.Dequeue(), _isNextRideLeft);
            _isNextRideLeft = !_isNextRideLeft;
            _rides.Add(ride);
            PlaceOnChute(bodies[ride.DieIndex], ride, dieSize);
            OnRideStarted?.Invoke(arrival);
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
            float rainInterval = _chute.MaxEntrySeconds / Mathf.Max(1, _waitingIndices.Count + 1);
            return Mathf.Min(_chute.EntryIntervalSeconds, rainInterval);
        }

        private void CloseWhenEmpty(float deltaTime)
        {
            if (_waitingIndices.Count > 0 || _rides.Count > 0 || _isAwaitingLanding)
            {
                _closeTimer = 0f;
                return;
            }

            _closeTimer += deltaTime;
            if (_closeTimer > _chute.CloseDelaySeconds)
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

        private Vector2 FindChuteTop(bool isLeft)
        {
            Rect tub = _settings.TubBounds;
            Vector2 offset = _chute.ChuteTopOffsetFromTubCorner;
            return isLeft
                ? new Vector2(tub.xMin - offset.x, tub.yMax + offset.y)
                : new Vector2(tub.xMax + offset.x, tub.yMax + offset.y);
        }

        private Vector2 FindChuteBottom(bool isLeft)
        {
            Rect tub = _settings.TubBounds;
            return new Vector2(isLeft ? tub.xMin : tub.xMax, _settings.EntranceBottomY);
        }

        // 프로토타입처럼 진행도를 제곱해 슈트 끝으로 갈수록 빨라지게 하고, 굴러간 거리만큼 회전시킨다.
        private void PlaceOnChute(PhysicsBody body, ChuteRide ride, float dieSize)
        {
            Vector2 top = FindChuteTop(ride.IsLeft);
            Vector2 chute = FindChuteBottom(ride.IsLeft) - top;
            Vector2 upNormal = Vector2.Perpendicular(chute).normalized;
            if (upNormal.y < 0f)
            {
                upNormal = -upNormal;
            }

            float eased = ride.Progress * ride.Progress;
            float rolledAngle = chute.magnitude * eased / (dieSize * RollingRadiusPerSize);
            body.position = top + (chute * eased) + (upNormal * dieSize * _chute.RideHeightPerDieSize);
            body.rotation = new PhysicsRotate(ride.IsLeft ? -rolledAngle : rolledAngle);
        }

        private void ReleaseIntoTub(PhysicsBody body, ChuteRide ride, float dieSize)
        {
            Rect tub = _settings.TubBounds;
            float radius = dieSize * _settings.ColliderRadiusPerSize;
            float direction = ride.IsLeft ? 1f : -1f;
            float x = ride.IsLeft ? tub.xMin + radius : tub.xMax - radius;
            float y = Mathf.Clamp(_settings.EntranceBottomY - radius, tub.yMin + radius, tub.yMax - radius);
            body.type = PhysicsBody.BodyType.Dynamic;
            body.position = new Vector2(x, y);
            body.ApplyMassFromShapes();
            body.linearVelocity = new Vector2(direction * _chute.RollEntrySpeed(), _chute.RollEntryUpSpeed());
            body.angularVelocity = -direction * _chute.RollEntrySpin();
            body.awake = true;
        }

        private struct ChuteRide
        {
            public ChuteRide(int dieIndex, bool isLeft)
            {
                DieIndex = dieIndex;
                IsLeft = isLeft;
                Progress = 0f;
            }

            public int DieIndex { get; }

            public bool IsLeft { get; }

            public float Progress { get; set; }
        }
    }
}
