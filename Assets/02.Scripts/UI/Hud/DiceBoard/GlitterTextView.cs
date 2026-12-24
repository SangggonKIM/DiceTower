using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Game.UI
{
    // 글자가 한 자씩 일렁이고, 그 위로 빛이 지나가거나 색이 무지개처럼 돈다. 희귀한 주사위의 숫자를 돋보이게 한다.
    public sealed class GlitterTextView : MonoBehaviour
    {
        private const int VerticesPerCharacter = 4;
        private const float CharacterPhase = 0.16f;
        private const float GlitterSharpness = 6f;

        [SerializeField] private TMP_Text _text;
        [SerializeField] private TextCharacterMover _characterMover;
        [SerializeField, Min(0.1f)] private float _waveSeconds = 1.6f;

        private Tween _waving;
        private float _letterWaveHeight;
        private float _glitterStrength;
        private float _hueRange;

        public TMP_Text Text
        {
            get { return _text; }
        }

        public void ApplyLook(DiceStandLook look, Color color)
        {
            _text.color = color;
            _letterWaveHeight = look.LetterWaveHeight;
            _glitterStrength = look.GlitterStrength;
            _hueRange = look.HueRange;
            RestartWave();
        }

        private void OnEnable()
        {
            _text.OnPreRenderText += PaintCharacters;
            RestartWave();
        }

        private void OnDisable()
        {
            _text.OnPreRenderText -= PaintCharacters;
            _waving?.Kill();
        }

        // 글자를 옮기는 동안 글자 그림이 매 프레임 새로 만들어지므로 색도 그때 함께 입힌다.
        private void RestartWave()
        {
            _waving?.Kill();
            if (isActiveAndEnabled && (_letterWaveHeight > 0f || _glitterStrength > 0f || _hueRange > 0f))
            {
                _waving = _characterMover.MoveRepeatedly(_waveSeconds, WaveAt).SetUpdate(true);
            }
        }

        private Vector2 WaveAt(int characterIndex, float progress)
        {
            return new Vector2(0f, Mathf.Sin((progress - (characterIndex * CharacterPhase)) * Mathf.PI * 2f) * _letterWaveHeight);
        }

        private void PaintCharacters(TMP_TextInfo textInfo)
        {
            if (_glitterStrength <= 0f && _hueRange <= 0f)
            {
                return;
            }

            for (int characterIndex = 0; characterIndex < textInfo.characterCount; characterIndex++)
            {
                TMP_CharacterInfo character = textInfo.characterInfo[characterIndex];
                if (!character.isVisible)
                {
                    continue;
                }

                Color32 color = ColorAt(characterIndex);
                Color32[] colors = textInfo.meshInfo[character.materialReferenceIndex].colors32;
                for (int corner = 0; corner < VerticesPerCharacter; corner++)
                {
                    colors[character.vertexIndex + corner] = color;
                }
            }
        }

        private Color ColorAt(int characterIndex)
        {
            float phase = (Time.unscaledTime / _waveSeconds) - (characterIndex * CharacterPhase);
            Color color = HueCycle.Shift(_text.color, _hueRange, phase);
            float glint = Mathf.Pow(0.5f + (0.5f * Mathf.Sin(phase * Mathf.PI * 2f)), GlitterSharpness);
            return Color.Lerp(color, Color.white, glint * _glitterStrength);
        }
    }
}
