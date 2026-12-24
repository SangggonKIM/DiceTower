using UnityEngine;

namespace Game.Ingame
{
    // 스윙하는 동안 통 테두리의 지난 자세를 몇 장 남겨 네온 잔상으로 보인다.
    public sealed class TubAfterimageView : MonoBehaviour
    {
        [SerializeField] private Transform _tubRoot;
        [Tooltip("최근 잔상부터. 색과 투명도는 각 렌더러에서 정한다.")]
        [SerializeField] private SpriteRenderer[] _afterimages;
        [SerializeField] private float _intervalSeconds = 0.028f;
        [SerializeField] private float _fadeSeconds = 0.12f;

        private ITubSwing _tubSwing;
        private Color[] _fullColors;
        private float _visibility;
        private float _elapsedSeconds;

        public void Construct(ITubSwing tubSwing)
        {
            _tubSwing = tubSwing;
        }

        private void Awake()
        {
            _fullColors = new Color[_afterimages.Length];
            for (int index = 0; index < _afterimages.Length; index++)
            {
                _fullColors[index] = _afterimages[index].color;
                _afterimages[index].enabled = false;
            }
        }

        private void LateUpdate()
        {
            if (_tubSwing == null)
            {
                return;
            }

            if (_tubSwing.IsSwinging && _visibility <= 0f)
            {
                GatherAtTub();
            }

            float target = _tubSwing.IsSwinging ? 1f : 0f;
            float nextVisibility = Mathf.MoveTowards(_visibility, target, Time.unscaledDeltaTime / _fadeSeconds);
            if (nextVisibility <= 0f && _visibility <= 0f)
            {
                return;
            }

            _visibility = nextVisibility;
            DrawVisibility();
            _elapsedSeconds += Time.unscaledDeltaTime;
            if (_elapsedSeconds >= _intervalSeconds)
            {
                _elapsedSeconds = 0f;
                ShiftPoses();
            }
        }

        private void GatherAtTub()
        {
            foreach (SpriteRenderer afterimage in _afterimages)
            {
                CopyPose(_tubRoot, afterimage.transform);
            }
        }

        private void ShiftPoses()
        {
            for (int index = _afterimages.Length - 1; index > 0; index--)
            {
                CopyPose(_afterimages[index - 1].transform, _afterimages[index].transform);
            }

            CopyPose(_tubRoot, _afterimages[0].transform);
        }

        private static void CopyPose(Transform source, Transform target)
        {
            target.SetPositionAndRotation(source.position, source.rotation);
        }

        private void DrawVisibility()
        {
            for (int index = 0; index < _afterimages.Length; index++)
            {
                Color color = _fullColors[index];
                color.a *= _visibility;
                _afterimages[index].color = color;
                _afterimages[index].enabled = _visibility > 0f;
            }
        }
    }
}
