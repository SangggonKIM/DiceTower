using UnityEngine;

namespace Game.Ingame
{
    // 손맛 튜닝값(기획서 17절 CONFIG). 게임 밸런스 수치는 Title Data(BalanceTable)에 둔다.
    // 길이 단위는 월드 유닛이며, 카메라 orthographic size 5.4 기준 1유닛 = 100px(1080p)이다.
    // 프로토타입 값은 통 px x 0.024 = 월드 유닛으로 옮겼다(통 1px = 무대 2px = 1080p 2.4px).
    [CreateAssetMenu(fileName = "DiceTubSettings", menuName = "DiceTower/Dice Tub Settings")]
    public sealed class DiceTubSettings : ScriptableObject
    {
        [Header("Tub")]
        [SerializeField] private Rect _tubBounds = new Rect(-4.8f, -5.22f, 9.41f, 9f);
        [SerializeField] private float _headroomLineY = 2.22f;
        [SerializeField] private float _entranceBottomY = 2.24f;
        [SerializeField] private float _entranceTopY = 3.06f;

        [Header("Die Size")]
        [SerializeField] private float _dieMaxSize = 0.624f;
        [SerializeField] private float _dieMinSize = 0.288f;
        [SerializeField] private float _colliderRadiusPerSize = 0.55f;

        [Header("Simulation")]
        [SerializeField] private float _gravity = 23.5f;
        [SerializeField] private float _fixedTimeStep = 1f / 60f;
        [SerializeField] private int _maxStepsPerFrame = 4;
        [SerializeField] private int _solverSubSteps = 4;
        [SerializeField] private float _friction = 0.3f;
        [SerializeField] private float _dieBounciness = 0.3f;
        [SerializeField] private float _wallBounciness = 0.45f;
        [SerializeField] private float _floorBounciness = 0.3f;
        [SerializeField] private float _bounceThresholdSpeed = 2.88f;
        [SerializeField] private float _maxDieSpeed = 21.6f;
        [SerializeField] private float _rollingResistance = 0.2f;
        [SerializeField] private float _linearDamping;
        [SerializeField] private float _angularDamping = 0.5f;

        [Header("Shake")]
        [SerializeField] private DiceShakeKick _quickShakeKick = new DiceShakeKick();
        [SerializeField] private DiceShakeKick _chargeShakeKick = new DiceShakeKick();

        [Header("Tub Wobble")]
        [SerializeField] private float _wobbleAmplitude = 0.168f;
        [SerializeField] private float _quickWobbleFrequency = 75f;
        [SerializeField] private float _chargeWobbleFrequency = 40f;
        [SerializeField] private float _chargeWobbleFrequencyPerGauge = 30f;
        [SerializeField] private float _chargeWobbleAmplitudeScale = 0.35f;

        [Header("Toss")]
        [SerializeField] private float _tossUpSpeedMin = 7.2f;
        [SerializeField] private float _tossUpSpeedMax = 12.5f;
        [SerializeField] private float _tossSideSpeed = 4.08f;
        [SerializeField] private float _tossSpinDegrees = 917f;

        [Header("Toss Again (LUCKY SIX)")]
        [SerializeField] private DiceRetossSettings _retoss = new DiceRetossSettings();

        [Header("Settle")]
        [SerializeField] private float _settleSpeed = 0.53f;
        [SerializeField] private float _settleHoldSeconds = 0.25f;

        [Header("Impact")]
        [SerializeField] private float _weakImpactSpeed = 2.5f;
        [SerializeField] private float _strongImpactSpeed = 11f;

        [Header("Chute Entry")]
        [SerializeField] private DiceChuteSettings _chute = new DiceChuteSettings();

        [Header("Debug")]
        [SerializeField] private bool _isPhysicsDebugDrawOn;

        public bool IsPhysicsDebugDrawOn
        {
            get { return _isPhysicsDebugDrawOn; }
        }

        public Rect TubBounds
        {
            get { return _tubBounds; }
        }

        public float HeadroomLineY
        {
            get { return _headroomLineY; }
        }

        public float EntranceBottomY
        {
            get { return _entranceBottomY; }
        }

        public float EntranceTopY
        {
            get { return _entranceTopY; }
        }

        public float DieMaxSize
        {
            get { return _dieMaxSize; }
        }

        public float DieMinSize
        {
            get { return _dieMinSize; }
        }

        public float ColliderRadiusPerSize
        {
            get { return _colliderRadiusPerSize; }
        }

        public float Gravity
        {
            get { return _gravity; }
        }

        public float FixedTimeStep
        {
            get { return _fixedTimeStep; }
        }

        public int MaxStepsPerFrame
        {
            get { return _maxStepsPerFrame; }
        }

        public int SolverSubSteps
        {
            get { return _solverSubSteps; }
        }

        public float Friction
        {
            get { return _friction; }
        }

        public float DieBounciness
        {
            get { return _dieBounciness; }
        }

        public float WallBounciness
        {
            get { return _wallBounciness; }
        }

        public float FloorBounciness
        {
            get { return _floorBounciness; }
        }

        public float BounceThresholdSpeed
        {
            get { return _bounceThresholdSpeed; }
        }

        public float MaxDieSpeed
        {
            get { return _maxDieSpeed; }
        }

        public float RollingResistance
        {
            get { return _rollingResistance; }
        }

        public float LinearDamping
        {
            get { return _linearDamping; }
        }

        public float AngularDamping
        {
            get { return _angularDamping; }
        }

        public DiceShakeKick QuickShakeKick
        {
            get { return _quickShakeKick; }
        }

        public DiceShakeKick ChargeShakeKick
        {
            get { return _chargeShakeKick; }
        }

        public float WobbleAmplitude
        {
            get { return _wobbleAmplitude; }
        }

        public float QuickWobbleFrequency
        {
            get { return _quickWobbleFrequency; }
        }

        public float ChargeWobbleFrequency
        {
            get { return _chargeWobbleFrequency; }
        }

        public float ChargeWobbleFrequencyPerGauge
        {
            get { return _chargeWobbleFrequencyPerGauge; }
        }

        public float ChargeWobbleAmplitudeScale
        {
            get { return _chargeWobbleAmplitudeScale; }
        }

        public float TossUpSpeedMin
        {
            get { return _tossUpSpeedMin; }
        }

        public float TossUpSpeedMax
        {
            get { return _tossUpSpeedMax; }
        }

        public float TossSideSpeed
        {
            get { return _tossSideSpeed; }
        }

        public float TossSpinDegrees
        {
            get { return _tossSpinDegrees; }
        }

        public DiceRetossSettings Retoss
        {
            get { return _retoss; }
        }

        public float SettleSpeed
        {
            get { return _settleSpeed; }
        }

        public float SettleHoldSeconds
        {
            get { return _settleHoldSeconds; }
        }

        public float WeakImpactSpeed
        {
            get { return _weakImpactSpeed; }
        }

        public float StrongImpactSpeed
        {
            get { return _strongImpactSpeed; }
        }

        public DiceChuteSettings Chute
        {
            get { return _chute; }
        }
    }
}
