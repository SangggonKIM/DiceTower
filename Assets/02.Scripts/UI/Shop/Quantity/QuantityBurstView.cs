using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 도미노 뒤에서 작은 주사위와 별빛이 부채꼴로 튀어나와 떨어지며 사라진다. 조각은 씬에 미리 놓아 두고 돌려 쓴다.
    public sealed class QuantityBurstView : MonoBehaviour
    {
        [SerializeField] private Image[] _pieces;
        [SerializeField, Min(0.05f)] private float _flightSeconds = 0.6f;
        [Tooltip("위쪽을 가운데로 좌우로 퍼지는 전체 각도.")]
        [SerializeField, Range(0f, 360f)] private float _spreadDegrees = 230f;
        [Tooltip("다 날아갔을 때 아래로 처지는 거리(기준 해상도 px).")]
        [SerializeField] private float _fallDistance = 70f;
        [SerializeField] private float _spinDegrees = 320f;
        [SerializeField, Range(0f, 1f)] private float _minDistanceRatio = 0.6f;

        private Tween _bursting;

        public int PieceCapacity
        {
            get { return _pieces.Length; }
        }

        private void Awake()
        {
            HidePieces();
        }

        private void OnDisable()
        {
            _bursting?.Kill();
            HidePieces();
        }

        public void Burst(int pieceCount, float distance)
        {
            _bursting?.Kill();
            HidePieces();
            if (pieceCount <= 0)
            {
                return;
            }

            Sequence bursting = DOTween.Sequence().SetUpdate(true).OnComplete(HidePieces);
            for (int pieceIndex = 0; pieceIndex < pieceCount; pieceIndex++)
            {
                bursting.Join(CreateFlight(_pieces[pieceIndex], DirectionOf(pieceIndex, pieceCount), distance * Random.Range(_minDistanceRatio, 1f)));
            }

            _bursting = bursting;
        }

        private Vector2 DirectionOf(int pieceIndex, int pieceCount)
        {
            float slotDegrees = _spreadDegrees / pieceCount;
            float degreesFromUp = (-_spreadDegrees * 0.5f) + (slotDegrees * (pieceIndex + Random.value));
            return Quaternion.Euler(0f, 0f, degreesFromUp) * Vector2.up;
        }

        private Tween CreateFlight(Image piece, Vector2 direction, float distance)
        {
            float spin = _spinDegrees * -Mathf.Sign(direction.x);
            piece.enabled = true;
            return ValueTween.Create(0f, 1f, _flightSeconds, progress =>
            {
                float travelled = DOVirtual.EasedValue(0f, distance, progress, Ease.OutCubic);
                float fallen = _fallDistance * progress * progress;
                RectTransform pieceTransform = piece.rectTransform;
                pieceTransform.anchoredPosition = (direction * travelled) + (Vector2.down * fallen);
                pieceTransform.localRotation = Quaternion.Euler(0f, 0f, spin * progress);
                pieceTransform.localScale = Vector3.one * DOVirtual.EasedValue(1f, 0f, progress, Ease.InCubic);
            });
        }

        private void HidePieces()
        {
            foreach (Image piece in _pieces)
            {
                piece.enabled = false;
            }
        }
    }
}
