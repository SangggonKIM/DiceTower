using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 글이 나타날 때 앞 글자부터 차례로 한 번 튀고, 그 뒤로는 작은 물결이 계속 지나간다. 세기는 쓰는 쪽이 정한다.
    public sealed class WavingTextView : MonoBehaviour
    {
        private const float CharacterPhase = 0.09f;
        private const float LastCharacterDelay = 0.5f;
        private const float SwayWidthRatio = 0.3f;

        [SerializeField] private TextCharacterMover _characterMover;

        private Tween _waving;

        public void Play(float hopHeight, float hopSeconds, float waveHeight, float waveSeconds)
        {
            Stop();
            int lastCharacter = Mathf.Max(1, _characterMover.CountCharacters() - 1);
            _characterMover.Move(hopSeconds, (characterIndex, progress) => HopAt((float)characterIndex / lastCharacter, progress, hopHeight));
            _waving = _characterMover
                .MoveRepeatedly(waveSeconds, (characterIndex, progress) => WaveAt(characterIndex, progress, waveHeight))
                .SetUpdate(true);
        }

        public void Stop()
        {
            _waving?.Kill();
        }

        private void OnDisable()
        {
            Stop();
        }

        private static Vector2 HopAt(float order, float progress, float height)
        {
            float ownProgress = Mathf.Clamp01((progress - (order * LastCharacterDelay)) / (1f - LastCharacterDelay));
            float remaining = 1f - ownProgress;
            return new Vector2(0f, Mathf.Abs(Mathf.Sin(ownProgress * Mathf.PI * 2f)) * remaining * height);
        }

        private static Vector2 WaveAt(int characterIndex, float progress, float height)
        {
            float angle = (progress - (characterIndex * CharacterPhase)) * Mathf.PI * 2f;
            return new Vector2(Mathf.Cos(angle) * height * SwayWidthRatio, Mathf.Sin(angle) * height);
        }
    }
}
