using DG.Tweening;
using UnityEngine;

namespace Game.Ingame
{
    // 평소 유리통에 드는 은은한 빛: 천장 조명이 숨 쉬듯 밝아졌다 어두워지고, 가끔 빛 띠가 유리를 훑고 지나간다.
    // 주사위 눈이 잘 보여야 해서 둘 다 아주 옅게 둔다.
    public sealed class TubGlassLightView : MonoBehaviour
    {
        private const float PixelWorldSize = 0.03f;

        [Header("천장 빛")]
        [SerializeField] private SpriteRenderer _lightShaft;
        [SerializeField, Range(0f, 1f)] private float _dimAlpha = 0.05f;
        [SerializeField, Range(0f, 1f)] private float _brightAlpha = 0.13f;
        [SerializeField] private float _breathSeconds = 2.6f;

        [Header("훑는 빛 띠")]
        [SerializeField] private Transform _sheen;
        [SerializeField] private float _sheenTravel = 9f;
        [SerializeField] private float _sheenSeconds = 1.3f;
        [SerializeField] private float _sheenRestSeconds = 4.5f;

        private Tween _breathing;
        private Tween _sweeping;

        private void OnEnable()
        {
            PlaceSheen(-_sheenTravel);
            SetShaftAlpha(_dimAlpha);
            // 배경 조명처럼 배속(SPEED)·히트스톱과 상관없이 흐르게 실제 시간을 쓴다.
            _breathing = DOTween.To(() => _dimAlpha, SetShaftAlpha, _brightAlpha, _breathSeconds)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
            _sweeping = DOTween.Sequence()
                .AppendInterval(_sheenRestSeconds)
                .Append(DOTween.To(() => -_sheenTravel, PlaceSheen, _sheenTravel, _sheenSeconds).SetEase(Ease.InOutSine))
                .SetLoops(-1)
                .SetUpdate(true);
        }

        private void OnDisable()
        {
            _breathing?.Kill();
            _sweeping?.Kill();
        }

        private void SetShaftAlpha(float alpha)
        {
            Color color = _lightShaft.color;
            color.a = alpha;
            _lightShaft.color = color;
        }

        private void PlaceSheen(float x)
        {
            Vector3 position = _sheen.localPosition;
            position.x = Mathf.Round(x / PixelWorldSize) * PixelWorldSize;
            _sheen.localPosition = position;
        }
    }
}
