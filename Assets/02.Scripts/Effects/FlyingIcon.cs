using System;
using DG.Tweening;
using Game.Common;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Effects
{
    // 점수 젬·동전처럼 UI 위를 날아가는 아이콘 하나. FlyingIconSpawner가 풀에서 꺼내 쓴다.
    public sealed class FlyingIcon : MonoBehaviour, IPoolable
    {
        private const float AppearSeconds = 0.08f;

        [SerializeField] private Image _image;

        private Sequence _flightSequence;

        public void Fly(Color color, Vector3 from, Vector3 to, float delaySeconds, float flightSeconds, Action onArrived, Action<FlyingIcon> onFinished)
        {
            Transform iconTransform = transform;
            iconTransform.position = from;
            iconTransform.localScale = Vector3.zero;
            _image.color = color;

            _flightSequence = DOTween.Sequence()
                .AppendInterval(delaySeconds)
                .Append(iconTransform.DOScale(1f, AppearSeconds))
                .Append(iconTransform.DOMove(to, flightSeconds).SetEase(Ease.InQuad))
                .OnComplete(() =>
                {
                    onArrived?.Invoke();
                    onFinished(this);
                });
        }

        public void OnRentFromPool()
        {
        }

        public void OnReturnToPool()
        {
            _flightSequence?.Kill();
        }
    }
}
