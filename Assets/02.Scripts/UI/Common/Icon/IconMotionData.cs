using UnityEngine;

namespace Game.UI
{
    // 아이콘이 되풀이하는 움직임 하나(돌기, 흔들리기, 폴짝 뛰기 등). 새 움직임은 코드 없이 에셋으로 추가한다.
    [CreateAssetMenu(fileName = "icon_motion_new", menuName = "DiceTower/UI/Icon Motion")]
    public sealed class IconMotionData : ScriptableObject
    {
        [SerializeField, Min(0.1f)] private float _cycleSeconds = 2f;
        [Tooltip("돌고 늘어나는 중심. (0.5, 0)이면 아이콘 바닥이다.")]
        [SerializeField] private Vector2 _pivot = new Vector2(0.5f, 0.5f);

        [Header("한 주기(0~1) 동안의 변화. 위치는 아이콘 픽셀 단위")]
        [SerializeField] private AnimationCurve _offsetX = AnimationCurve.Constant(0f, 1f, 0f);
        [SerializeField] private AnimationCurve _offsetY = AnimationCurve.Constant(0f, 1f, 0f);
        [SerializeField] private AnimationCurve _angle = AnimationCurve.Constant(0f, 1f, 0f);
        [SerializeField] private AnimationCurve _scaleX = AnimationCurve.Constant(0f, 1f, 1f);
        [SerializeField] private AnimationCurve _scaleY = AnimationCurve.Constant(0f, 1f, 1f);

        public Vector2 Pivot
        {
            get { return _pivot; }
        }

        public IconPose PoseAt(float seconds)
        {
            float cycle = Mathf.Repeat(seconds / _cycleSeconds, 1f);
            var offset = new Vector2(Mathf.Round(_offsetX.Evaluate(cycle)), Mathf.Round(_offsetY.Evaluate(cycle)));
            return new IconPose(offset, _angle.Evaluate(cycle), new Vector2(_scaleX.Evaluate(cycle), _scaleY.Evaluate(cycle)));
        }
    }
}
