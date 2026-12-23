using System;
using DG.Tweening;

namespace Game.UI
{
    // DOVirtual.Float은 값을 OnUpdate로 넘겨서 시퀀스 안에서 마지막 값이 빠질 수 있어, setter에 바로 연결한다.
    public static class ValueTween
    {
        public static Tween Create(float from, float to, float duration, Action<float> apply)
        {
            return DOTween.To(() => from, value => apply(value), to, duration).SetEase(Ease.Linear);
        }
    }
}
