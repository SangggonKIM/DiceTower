using UnityEngine;

namespace Game.UI
{
    // 증강 카드의 움직임. 모든 시간은 배속·일시정지와 무관한 실제 시간이다.
    [CreateAssetMenu(fileName = "augment_card_feel", menuName = "DiceTower/Augment/Card Feel")]
    public sealed class AugmentCardFeelData : ScriptableObject
    {
        [Header("마우스를 올렸을 때")]
        [SerializeField, Min(1f)] private float _hoverScale = 1.06f;
        [SerializeField, Range(0f, 30f)] private float _maxTiltDegrees = 12f;
        [Tooltip("커지고 기우는 데 걸리는 시간. 작을수록 마우스에 바로 붙는다.")]
        [SerializeField, Min(0.01f)] private float _followSeconds = 0.08f;
        [SerializeField, Min(0.05f)] private float _shineSeconds = 0.55f;

        [Header("그림자")]
        [SerializeField] private Vector2 _restShadowOffset = new Vector2(8f, -10f);
        [SerializeField] private Vector2 _hoverShadowOffset = new Vector2(20f, -28f);
        [SerializeField, Range(0f, 1f)] private float _restShadowOpacity = 0.55f;
        [SerializeField, Range(0f, 1f)] private float _hoverShadowOpacity = 0.4f;

        [Header("나눠 주기(카드 한 장은 날아오기 + 뒤집기)")]
        [Tooltip("다음 카드가 출발하기까지의 간격.")]
        [SerializeField, Min(0f)] private float _dealIntervalSeconds = 0.12f;
        [SerializeField, Min(0.05f)] private float _dealFlySeconds = 0.24f;
        [SerializeField, Min(0.05f)] private float _dealFlipSeconds = 0.16f;
        [SerializeField] private float _dealSpinDegrees = -28f;
        [SerializeField, Min(0.1f)] private float _dealStartScale = 1.12f;

        [Header("가만히 있을 때")]
        [SerializeField, Range(0f, 10f)] private float _swayDegrees = 1.5f;
        [SerializeField, Min(0f)] private float _swayHeight = 3f;
        [SerializeField, Min(0.2f)] private float _swaySeconds = 3.6f;
        [Tooltip("카드 그림 속 움직임의 빠르기(초당 장 수).")]
        [SerializeField, Range(1f, 30f)] private float _loopFramesPerSecond = 10f;

        [Header("골랐을 때")]
        [SerializeField, Min(0f)] private float _selectLift = 26f;
        [SerializeField, Min(0.01f)] private float _selectFollowSeconds = 0.07f;
        [Tooltip("고르지 않은 카드에 곱하는 색.")]
        [SerializeField] private Color _dimColor = new Color(0.38f, 0.38f, 0.44f);
        [SerializeField, Min(0.05f)] private float _claimButtonPopSeconds = 0.22f;

        [Header("받기(커지기 + 날아가기)")]
        [SerializeField, Min(0.05f)] private float _claimGrowSeconds = 0.2f;
        [SerializeField, Min(1f)] private float _claimGrowScale = 1.15f;
        [SerializeField, Min(0.05f)] private float _claimFlySeconds = 0.4f;
        [SerializeField, Range(0f, 1f)] private float _claimEndScale = 0.1f;
        [SerializeField] private float _claimSpinDegrees = 18f;
        [Tooltip("고르지 않은 카드가 작아져 사라지는 시간.")]
        [SerializeField, Min(0.05f)] private float _dismissSeconds = 0.3f;

        public float HoverScale
        {
            get { return _hoverScale; }
        }

        public float MaxTiltDegrees
        {
            get { return _maxTiltDegrees; }
        }

        public float FollowSeconds
        {
            get { return _followSeconds; }
        }

        public float ShineSeconds
        {
            get { return _shineSeconds; }
        }

        public float DealIntervalSeconds
        {
            get { return _dealIntervalSeconds; }
        }

        public float DealFlySeconds
        {
            get { return _dealFlySeconds; }
        }

        public float DealFlipSeconds
        {
            get { return _dealFlipSeconds; }
        }

        public float DealSpinDegrees
        {
            get { return _dealSpinDegrees; }
        }

        public float DealStartScale
        {
            get { return _dealStartScale; }
        }

        public float SwayDegrees
        {
            get { return _swayDegrees; }
        }

        public float SwayHeight
        {
            get { return _swayHeight; }
        }

        public float SwaySeconds
        {
            get { return _swaySeconds; }
        }

        public float LoopFramesPerSecond
        {
            get { return _loopFramesPerSecond; }
        }

        public float SelectLift
        {
            get { return _selectLift; }
        }

        public float SelectFollowSeconds
        {
            get { return _selectFollowSeconds; }
        }

        public Color DimColor
        {
            get { return _dimColor; }
        }

        public float ClaimButtonPopSeconds
        {
            get { return _claimButtonPopSeconds; }
        }

        public float ClaimGrowSeconds
        {
            get { return _claimGrowSeconds; }
        }

        public float ClaimGrowScale
        {
            get { return _claimGrowScale; }
        }

        public float ClaimFlySeconds
        {
            get { return _claimFlySeconds; }
        }

        public float ClaimEndScale
        {
            get { return _claimEndScale; }
        }

        public float ClaimSpinDegrees
        {
            get { return _claimSpinDegrees; }
        }

        public float DismissSeconds
        {
            get { return _dismissSeconds; }
        }

        public Vector2 ShadowOffsetAt(float hoverAmount)
        {
            return Vector2.Lerp(_restShadowOffset, _hoverShadowOffset, hoverAmount);
        }

        public float ShadowOpacityAt(float hoverAmount)
        {
            return Mathf.Lerp(_restShadowOpacity, _hoverShadowOpacity, hoverAmount);
        }
    }
}
