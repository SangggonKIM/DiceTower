using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.LowLevelPhysics2D;
using Random = UnityEngine.Random;

namespace Game.Ingame
{
    // 주사위 통의 물리 월드. 움직임만 담당하고 눈·점수는 정착 이벤트를 받은 쪽(Core)이 정한다.
    // 기획서 17절: 주사위는 원형 충돌, 회전은 시각용이며 정착하면 각도를 90° 단위로 스냅한다.
    public sealed class DiceTubPhysics : IDiceTub, IDiceTubPoses, IDiceTubSimulation, IDiceTubDiagnostics
    {
        private const float SnapAngleDegrees = 90f;
        private const float SpawnSpacingPerSize = 1.15f;
        // 홀수 줄을 반 칸 밀어 쌓아 줄 간격을 좁힌다. 694개를 처음 채울 때 통 높이를 넘지 않게 한다.
        private const float SpawnRowSpacingPerSize = 1f;
        private const float EvenRowStagger = 0.25f;
        private const float OddRowStagger = 0.75f;
        private const float SpawnJitterPerSize = 0.2f;
        private const double StepTimeSmoothing = 0.05;
        private const float SpeedFactorTolerance = 0.01f;

        private readonly DiceTubSettings _settings;
        private readonly float _fillArea;
        private PhysicsWorld _world;
        private readonly PhysicsShapeDefinition _dieSurfaceDefinition;
        private readonly DiceSettleTracker _settleTracker;
        private readonly DiceHatchEntry _hatchEntry;
        private readonly DiceImpactSensor _impactSensor;
        private readonly DiceRetosser _retosser;
        private readonly ITubSwing _tubSwing;
        private readonly List<PhysicsBody> _dieBodies = new List<PhysicsBody>();
        private readonly List<PhysicsShape> _dieShapes = new List<PhysicsShape>();
        private readonly List<float?> _snappedAngles = new List<float?>();
        private readonly Stopwatch _stepStopwatch = new Stopwatch();

        private TubMotion _motion = TubMotion.Resting;
        private float _stepAccumulator;
        private float _shakeKickElapsed;
        private DiceShakeKick _shakeKick;
        private float _shakeGauge;
        private float _dieSize;
        private bool _isDisposed;

        public DiceTubPhysics(DiceTubSettings settings, DiceHatchEntry hatchEntry, DiceImpactSensor impactSensor, ITubSwing tubSwing, int maxDiceCount)
        {
            _settings = settings;
            _hatchEntry = hatchEntry;
            _impactSensor = impactSensor;
            _tubSwing = tubSwing;
            _fillArea = maxDiceCount * settings.DieMinSize * settings.DieMinSize;
            _dieSize = settings.DieMaxSize;
            _settleTracker = new DiceSettleTracker(settings.SettleSpeed, settings.SettleHoldSeconds);
            _retosser = new DiceRetosser(settings.Retoss);
            _dieSurfaceDefinition = CreateDieSurfaceDefinition();
            _world = PhysicsWorld.Create(CreateWorldDefinition(settings));
            CreateWalls();
        }

        public event Action<int> OnDieSettled;

        public event Action OnAllSettled;

        public event Action<int> OnDieTossedAgain;

        private enum TubMotion
        {
            Resting,
            Shaking,
            Flying,
        }

        public int DieCount
        {
            get { return _dieBodies.Count; }
        }

        public int AwakeDieCount
        {
            get { return _world.awakeBodyCount; }
        }

        public double AverageStepMilliseconds { get; private set; }

        public DiePose GetDiePose(int dieIndex)
        {
            PhysicsBody body = _dieBodies[dieIndex];
            float angleDegrees = _snappedAngles[dieIndex] ?? body.rotation.angle * Mathf.Rad2Deg;
            return new DiePose(body.position, angleDegrees, _dieSize);
        }

        public void SetDieCount(int dieCount, DiceArrival arrival)
        {
            if (_motion != TubMotion.Resting)
            {
                throw new InvalidOperationException("굴리는 중에는 통의 주사위 수를 바꿀 수 없다.");
            }

            while (_dieBodies.Count > dieCount)
            {
                RemoveLastDie();
            }

            _hatchEntry.DropDiceFrom(dieCount);
            ResizeDice(CalculateDieSize(dieCount));

            // 처음 채울 때는 바로 쌓고, 그 뒤에 늘어난 주사위는 덮개에서 떨어진다.
            bool isEnteringByHatch = _dieBodies.Count > 0;
            int spawnStartCount = _dieBodies.Count;
            while (_dieBodies.Count < dieCount)
            {
                if (isEnteringByHatch)
                {
                    AddDie(_hatchEntry.WaitingPosition, PhysicsBody.BodyType.Kinematic);
                    _hatchEntry.Enqueue(_dieBodies.Count - 1);
                    continue;
                }

                AddDie(CalculateSpawnPosition(_dieBodies.Count - spawnStartCount), PhysicsBody.BodyType.Dynamic);
            }

            int arrivedCount = _dieBodies.Count - spawnStartCount;
            if (isEnteringByHatch && arrival == DiceArrival.FreeDiceRain && arrivedCount > 0)
            {
                _hatchEntry.BeginFreeDiceRain(arrivedCount);
            }
        }

        public void StartShake()
        {
            BeginShake(_settings.QuickShakeKick);
        }

        public void StartChargeShake()
        {
            BeginShake(_settings.ChargeShakeKick);
        }

        public void SetShakeGauge(float gauge)
        {
            _shakeGauge = gauge;
        }

        public void StopShake()
        {
            if (_motion == TubMotion.Shaking)
            {
                _motion = TubMotion.Resting;
            }
        }

        public void Toss(float tossPower)
        {
            _hatchEntry.FinishAll(_dieBodies, _dieSize);
            _motion = TubMotion.Flying;
            _settleTracker.ResetAll(_dieBodies.Count);
            _retosser.Clear();
            float spinRadians = _settings.TossSpinDegrees * Mathf.Deg2Rad;
            for (int dieIndex = 0; dieIndex < _dieBodies.Count; dieIndex++)
            {
                PhysicsBody body = _dieBodies[dieIndex];
                float sideSpeed = Random.Range(-_settings.TossSideSpeed, _settings.TossSideSpeed);
                float upSpeed = Random.Range(_settings.TossUpSpeedMin, _settings.TossUpSpeedMax);
                body.linearVelocity = new Vector2(sideSpeed, upSpeed) * tossPower;
                body.angularVelocity = Random.Range(-spinRadians, spinRadians);
                body.awake = true;
                _snappedAngles[dieIndex] = null;
            }

            FinishIfAllSettled();
        }

        public void TossDieAgain(int dieIndex)
        {
            _settleTracker.Unsettle(dieIndex);
            _retosser.Enqueue(dieIndex);
        }

        public void ForceSettleAll()
        {
            if (_motion != TubMotion.Flying)
            {
                return;
            }

            _retosser.Clear();

            for (int dieIndex = 0; dieIndex < _dieBodies.Count; dieIndex++)
            {
                PhysicsBody body = _dieBodies[dieIndex];
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
                if (_settleTracker.ForceSettle(dieIndex))
                {
                    SettleDie(dieIndex);
                }
            }

            FinishIfAllSettled();
        }

        public void Step(float gameDeltaTime, float realDeltaTime)
        {
            _hatchEntry.AdvanceRealTime(gameDeltaTime, realDeltaTime);
            float fixedTimeStep = _settings.FixedTimeStep;
            _stepAccumulator += gameDeltaTime;
            int maxStepCount = _settings.MaxStepsPerFrame * CalculateSpeedFactor(gameDeltaTime, realDeltaTime);
            int stepCount = 0;
            while (_stepAccumulator >= fixedTimeStep && stepCount < maxStepCount)
            {
                SimulateFixedStep(fixedTimeStep);
                _stepAccumulator -= fixedTimeStep;
                stepCount++;
            }

            // 느린 프레임에서 밀린 스텝을 다음 프레임에 몰아 돌리면 더 느려지므로 버린다.
            _stepAccumulator = Mathf.Min(_stepAccumulator, fixedTimeStep);
        }

        private static int CalculateSpeedFactor(float gameDeltaTime, float realDeltaTime)
        {
            if (realDeltaTime <= 0f)
            {
                return 1;
            }

            return Mathf.Max(1, Mathf.CeilToInt((gameDeltaTime / realDeltaTime) - SpeedFactorTolerance));
        }

        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _world.Destroy();
        }

        private static PhysicsWorldDefinition CreateWorldDefinition(DiceTubSettings settings)
        {
            PhysicsWorldDefinition definition = PhysicsWorldDefinition.defaultDefinition;
            definition.simulationMode = SimulationMode2D.Script;
            definition.gravity = new Vector2(0f, -settings.Gravity);
            definition.simulationSubSteps = settings.SolverSubSteps;
            definition.bounceThreshold = settings.BounceThresholdSpeed;
            definition.maximumLinearSpeed = settings.MaxDieSpeed;
            definition.contactHitEventThreshold = settings.WeakImpactSpeed;

            // 기본값은 에디터에서 모든 충돌체를 Game 뷰에 그려 스프라이트를 가린다.
            definition.drawOptions = settings.IsPhysicsDebugDrawOn
                ? PhysicsWorld.DrawOptions.DefaultAll
                : PhysicsWorld.DrawOptions.Off;
            return definition;
        }

        private PhysicsShapeDefinition CreateDieSurfaceDefinition()
        {
            PhysicsShapeDefinition definition = CreateSurfaceDefinition(_settings.DieBounciness, _settings.RollingResistance);
            definition.hitEvents = true;
            return definition;
        }

        private PhysicsShapeDefinition CreateSurfaceDefinition(float bounciness, float rollingResistance)
        {
            PhysicsShapeDefinition definition = PhysicsShapeDefinition.defaultDefinition;
            PhysicsShape.SurfaceMaterial material = definition.surfaceMaterial;
            material.friction = _settings.Friction;
            material.bounciness = bounciness;
            material.rollingResistance = rollingResistance;
            definition.surfaceMaterial = material;
            return definition;
        }

        private void CreateWalls()
        {
            PhysicsBodyDefinition wallBodyDefinition = PhysicsBodyDefinition.defaultDefinition;
            wallBodyDefinition.type = PhysicsBody.BodyType.Static;
            PhysicsBody wallBody = _world.CreateBody(wallBodyDefinition);

            DiceTubShape shape = _settings.TubShape;
            PhysicsShapeDefinition floorSurfaceDefinition = CreateSurfaceDefinition(_settings.FloorBounciness, 0f);
            PhysicsShapeDefinition wallSurfaceDefinition = CreateSurfaceDefinition(_settings.WallBounciness, 0f);
            wallBody.CreateShape(SegmentGeometry.Create(shape.FloorLeft, shape.FloorRight), floorSurfaceDefinition);
            wallBody.CreateShape(SegmentGeometry.Create(shape.FloorLeft, shape.CeilingLeft), wallSurfaceDefinition);
            wallBody.CreateShape(SegmentGeometry.Create(shape.FloorRight, shape.CeilingRight), wallSurfaceDefinition);
            wallBody.CreateShape(SegmentGeometry.Create(shape.CeilingLeft, shape.CeilingRight), wallSurfaceDefinition);
        }

        // 기획서 8절: 최대 개수를 채웠을 때 최소 크기가 되도록, 개수가 늘수록 같은 면적을 나눠 쓴다.
        private float CalculateDieSize(int dieCount)
        {
            float sharedSize = Mathf.Sqrt(_fillArea / Mathf.Max(dieCount, 1));
            return Mathf.Clamp(sharedSize, _settings.DieMinSize, _settings.DieMaxSize);
        }

        // 뚜껑이 닫힌 뒤 스윙이 시작돼야 주사위를 튀긴다.
        private bool IsSwinging
        {
            get { return _motion == TubMotion.Shaking && _tubSwing.IsSwinging; }
        }

        private float ColliderRadius
        {
            get { return _dieSize * _settings.ColliderRadiusPerSize; }
        }

        private void ResizeDice(float dieSize)
        {
            if (Mathf.Approximately(dieSize, _dieSize))
            {
                return;
            }

            _dieSize = dieSize;
            CircleGeometry geometry = CircleGeometry.Create(ColliderRadius);
            for (int dieIndex = 0; dieIndex < _dieShapes.Count; dieIndex++)
            {
                PhysicsShape shape = _dieShapes[dieIndex];
                shape.circleGeometry = geometry;
                PhysicsBody body = _dieBodies[dieIndex];
                body.ApplyMassFromShapes();
                body.awake = true;
            }
        }

        private Vector2 CalculateSpawnPosition(int spawnOrder)
        {
            DiceTubShape shape = _settings.TubShape;
            float spacing = _dieSize * SpawnSpacingPerSize;
            int row = 0;
            int column = spawnOrder;
            float y = shape.CeilingY - (spacing * 0.5f);
            int diceInRow = CountDiceInRow(y, spacing);
            while (column >= diceInRow)
            {
                column -= diceInRow;
                row++;
                y -= _dieSize * SpawnRowSpacingPerSize;
                diceInRow = CountDiceInRow(y, spacing);
            }

            float rowLeft = shape.CenterX - (diceInRow * spacing * 0.5f);
            float stagger = row % 2 == 0 ? EvenRowStagger : OddRowStagger;
            float jitter = Random.Range(-SpawnJitterPerSize, SpawnJitterPerSize) * _dieSize;
            return new Vector2(rowLeft + ((column + stagger) * spacing) + jitter, y);
        }

        private int CountDiceInRow(float y, float spacing)
        {
            float wallMargin = 2f * ColliderRadius;
            float width = (_settings.TubShape.CalculateHalfWidthAt(y) * 2f) - wallMargin;
            return Mathf.Max(1, Mathf.FloorToInt(width / spacing));
        }

        private void AddDie(Vector2 position, PhysicsBody.BodyType bodyType)
        {
            PhysicsBodyDefinition definition = PhysicsBodyDefinition.defaultDefinition;
            definition.type = bodyType;
            definition.position = position;
            definition.linearDamping = _settings.LinearDamping;
            definition.angularDamping = _settings.AngularDamping;
            PhysicsBody body = _world.CreateBody(definition);
            PhysicsShape shape = body.CreateShape(CircleGeometry.Create(ColliderRadius), _dieSurfaceDefinition);

            _dieBodies.Add(body);
            _dieShapes.Add(shape);
            _snappedAngles.Add(null);
        }

        private void RemoveLastDie()
        {
            int lastIndex = _dieBodies.Count - 1;
            _dieBodies[lastIndex].Destroy();
            _dieBodies.RemoveAt(lastIndex);
            _dieShapes.RemoveAt(lastIndex);
            _snappedAngles.RemoveAt(lastIndex);
        }

        private void SimulateFixedStep(float fixedTimeStep)
        {
            _hatchEntry.Advance(fixedTimeStep, _dieBodies, _dieSize);
            LeanGravityWithSwing();
            if (IsSwinging)
            {
                KickDiceWhileShaking(fixedTimeStep);
            }

            _stepStopwatch.Restart();
            _world.Simulate(fixedTimeStep);
            _stepStopwatch.Stop();
            RecordStepTime(_stepStopwatch.Elapsed.TotalMilliseconds);
            _impactSensor.SenseImpacts(_world);

            if (_motion == TubMotion.Flying)
            {
                _retosser.Advance(fixedTimeStep, _dieBodies, ReportTossedAgain);
                TrackSettling(fixedTimeStep);
            }
        }

        // 통은 그림만 기울고 벽은 그대로라, 중력을 기울여 주사위가 통과 함께 쏠리게 한다.
        private void LeanGravityWithSwing()
        {
            float sideAcceleration = IsSwinging ? _tubSwing.Lean * _settings.SloshAcceleration : 0f;
            _world.gravity = new Vector2(sideAcceleration, -_settings.Gravity);
        }

        private void KickDiceWhileShaking(float fixedTimeStep)
        {
            _shakeKickElapsed += fixedTimeStep;
            if (_shakeKickElapsed < _shakeKick.IntervalSeconds)
            {
                return;
            }

            _shakeKickElapsed = 0f;
            foreach (PhysicsBody body in _dieBodies)
            {
                if (!_shakeKick.RollKickChance(_shakeGauge))
                {
                    continue;
                }

                // 프로토타입처럼 위 속도는 덮어쓰고(쌓이지 않게) 옆 속도와 회전만 더한다.
                Vector2 velocity = body.linearVelocity;
                velocity.x += _shakeKick.RollSideSpeedChange(_shakeGauge);
                velocity.y = _shakeKick.RollUpSpeed(_shakeGauge);
                body.linearVelocity = velocity;
                body.angularVelocity += _shakeKick.RollSpinChangeRadians();
                body.awake = true;
            }
        }

        private void BeginShake(DiceShakeKick shakeKick)
        {
            _hatchEntry.FinishAll(_dieBodies, _dieSize);
            _motion = TubMotion.Shaking;
            _shakeKick = shakeKick;
            _shakeGauge = 0f;
            _shakeKickElapsed = shakeKick.IntervalSeconds;
        }

        private void TrackSettling(float fixedTimeStep)
        {
            for (int dieIndex = 0; dieIndex < _dieBodies.Count; dieIndex++)
            {
                if (_retosser.IsWaiting(dieIndex))
                {
                    continue;
                }

                PhysicsBody body = _dieBodies[dieIndex];
                float speed = body.linearVelocity.magnitude;
                if (_settleTracker.TrackDie(dieIndex, speed, body.awake, fixedTimeStep))
                {
                    SettleDie(dieIndex);
                }
            }

            FinishIfAllSettled();
        }

        private void SettleDie(int dieIndex)
        {
            float angleDegrees = _dieBodies[dieIndex].rotation.angle * Mathf.Rad2Deg;
            _snappedAngles[dieIndex] = Mathf.Round(angleDegrees / SnapAngleDegrees) * SnapAngleDegrees;
            OnDieSettled?.Invoke(dieIndex);
        }

        private void ReportTossedAgain(int dieIndex)
        {
            _snappedAngles[dieIndex] = null;
            OnDieTossedAgain?.Invoke(dieIndex);
        }

        private void FinishIfAllSettled()
        {
            if (_motion != TubMotion.Flying || _settleTracker.SettledCount < _dieBodies.Count)
            {
                return;
            }

            _motion = TubMotion.Resting;
            OnAllSettled?.Invoke();
        }

        private void RecordStepTime(double stepMilliseconds)
        {
            AverageStepMilliseconds += (stepMilliseconds - AverageStepMilliseconds) * StepTimeSmoothing;
        }
    }
}
