using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    // 강화할 때 TOTAL GOLD에서 칸으로 날아가는 칩. 미리 만든 칩 수가 동시에 날 수 있는 최대 개수다.
    public sealed class ChipFlightView : MonoBehaviour
    {
        [SerializeField] private RectTransform _from;
        [SerializeField] private Image[] _chips;
        [SerializeField, Min(0.01f)] private float _flightSeconds = 0.18f;
        [Tooltip("곧게 가지 않고 휘는 폭(기준 해상도 px).")]
        [SerializeField] private Vector2 _bend = new Vector2(0f, -110f);
        [SerializeField] private float _spinDegrees = 360f;

        private Tween[] _flights;

        // 모든 칩이 날고 있으면 false. 이때 onLanded는 부르지 않는다.
        public bool TryLaunch(Transform to, float delaySeconds, Action onLanded)
        {
            int chipIndex = Array.FindIndex(_chips, candidate => !candidate.enabled);
            if (chipIndex < 0 || !isActiveAndEnabled)
            {
                return false;
            }

            Image chip = _chips[chipIndex];
            chip.enabled = true;
            Vector3 startPosition = _from.position;
            MoveChip(chip, startPosition, to.position, 0f);
            _flights[chipIndex] = DOTween.Sequence()
                .AppendInterval(delaySeconds)
                .Append(ValueTween.Create(0f, 1f, _flightSeconds, progress => MoveChip(chip, startPosition, to.position, progress)).SetEase(Ease.InQuad))
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    chip.enabled = false;
                    onLanded();
                });
            return true;
        }

        private void Awake()
        {
            _flights = new Tween[_chips.Length];
            foreach (Image chip in _chips)
            {
                chip.enabled = false;
            }
        }

        // 화면이 꺼지면 날던 칩을 바로 도착시켜, 기다리던 칸이 옛 모습으로 남지 않게 한다.
        private void OnDisable()
        {
            foreach (Tween flight in _flights)
            {
                flight?.Complete();
            }
        }

        private void MoveChip(Image chip, Vector3 from, Vector3 to, float progress)
        {
            chip.transform.position = Vector3.Lerp(from, to, progress);
            chip.rectTransform.anchoredPosition += _bend * Mathf.Sin(progress * Mathf.PI);
            chip.transform.localRotation = Quaternion.Euler(0f, 0f, progress * _spinDegrees);
        }
    }
}
