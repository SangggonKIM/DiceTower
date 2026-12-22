using UnityEngine;

namespace Game.Ingame
{
    // 손맛 튜닝값(기획서 17절 CONFIG). 게임 밸런스 수치는 Title Data(BalanceTable)에 둔다.
    // 길이 단위는 월드 유닛이며, 카메라 orthographic size 5.4 기준 1유닛 = 100px(1080p)이다.
    [CreateAssetMenu(fileName = "DiceTubSettings", menuName = "DiceTower/Dice Tub Settings")]
    public sealed class DiceTubSettings : ScriptableObject
    {
        [Header("Tub")]
        [SerializeField] private Rect _tubBounds = new Rect(-4.9f, -5f, 9.8f, 10.2f);

        [Header("Die Size")]
        [SerializeField] private float _dieMaxSize = 0.44f;
        [SerializeField] private float _dieMinSize = 0.22f;
        [SerializeField] private float _colliderRadiusPerSize = 0.55f;

        [Header("Simulation")]
        [SerializeField] private float _gravity = 25f;
        [SerializeField] private float _fixedTimeStep = 1f / 60f;
        [SerializeField] private int _maxStepsPerFrame = 4;
        [SerializeField] private int _solverSubSteps = 4;
        [SerializeField] private float _friction = 0.4f;
        [SerializeField] private float _bounciness = 0.25f;
        [SerializeField] private float _linearDamping = 0.1f;
        [SerializeField] private float _angularDamping = 0.5f;

        [Header("Shake")]
        [SerializeField] private float _shakeKickInterval = 0.08f;
        [SerializeField] private float _shakeKickUpSpeed = 3f;
        [SerializeField] private float _shakeKickSideSpeed = 2f;

        [Header("Toss")]
        [SerializeField] private float _tossUpSpeedMin = 10f;
        [SerializeField] private float _tossUpSpeedMax = 15f;
        [SerializeField] private float _tossSideSpeed = 3f;
        [SerializeField] private float _tossSpinDegrees = 720f;

        [Header("Settle")]
        [SerializeField] private float _settleSpeed = 0.22f;
        [SerializeField] private float _settleHoldSeconds = 0.25f;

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

        public float Bounciness
        {
            get { return _bounciness; }
        }

        public float LinearDamping
        {
            get { return _linearDamping; }
        }

        public float AngularDamping
        {
            get { return _angularDamping; }
        }

        public float ShakeKickInterval
        {
            get { return _shakeKickInterval; }
        }

        public float ShakeKickUpSpeed
        {
            get { return _shakeKickUpSpeed; }
        }

        public float ShakeKickSideSpeed
        {
            get { return _shakeKickSideSpeed; }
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

        public float SettleSpeed
        {
            get { return _settleSpeed; }
        }

        public float SettleHoldSeconds
        {
            get { return _settleHoldSeconds; }
        }
    }
}
