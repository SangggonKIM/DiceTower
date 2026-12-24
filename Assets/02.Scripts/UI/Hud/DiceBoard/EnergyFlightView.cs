using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 점수판의 0에서 상자로 날아가는 빛 덩어리. 뒤따르는 잔상이 꼬리를 만든다.
    public sealed class EnergyFlightView : MonoBehaviour
    {
        [Tooltip("맨 앞 빛부터 꼬리 끝까지. 뒤로 갈수록 작고 옅게 둔다.")]
        [SerializeField] private Image[] _sparks;
        [SerializeField, Min(0f)] private float _followSeconds = 0.03f;
        [Tooltip("곧게 가지 않고 휘는 폭(기준 해상도 px).")]
        [SerializeField] private float _curveWidth = 90f;

        public Sequence CreateFlight(Transform from, Transform to, float seconds)
        {
            Sequence flight = DOTween.Sequence();
            for (int sparkOrder = 0; sparkOrder < _sparks.Length; sparkOrder++)
            {
                Image spark = _sparks[sparkOrder];
                flight.Insert(sparkOrder * _followSeconds, ValueTween.Create(0f, 1f, seconds, progress => MoveSpark(spark, from.position, to.position, progress))
                    .SetEase(Ease.InQuad)
                    .OnStart(() => spark.enabled = true)
                    .OnComplete(() => spark.enabled = false));
            }

            return flight;
        }

        public void Hide()
        {
            foreach (Image spark in _sparks)
            {
                spark.enabled = false;
            }
        }

        private void Awake()
        {
            Hide();
        }

        private void MoveSpark(Image spark, Vector3 from, Vector3 to, float progress)
        {
            spark.transform.position = Vector3.Lerp(from, to, progress);
            float bend = Mathf.Sin(progress * Mathf.PI) * _curveWidth;
            spark.rectTransform.anchoredPosition += new Vector2(bend, 0f);
        }
    }
}
