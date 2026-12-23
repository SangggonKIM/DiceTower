using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    public sealed class GameTitleView : MonoBehaviour
    {
        [SerializeField] private TitleLetterView[] _letters;
        [Tooltip("0이면 모든 글자가 연기 소리의 타격에 한꺼번에 사라지거나 나타난다.")]
        [SerializeField] private float _letterInterval;

        public Sequence CreateVanishSequence()
        {
            return CreateLetterSequence(letter => letter.CreateVanishSequence());
        }

        public Sequence CreateAppearSequence()
        {
            return CreateLetterSequence(letter => letter.CreateAppearSequence());
        }

        private Sequence CreateLetterSequence(Func<TitleLetterView, Sequence> createSequence)
        {
            Sequence sequence = DOTween.Sequence();
            for (int letterIndex = 0; letterIndex < _letters.Length; letterIndex++)
            {
                sequence.Insert(letterIndex * _letterInterval, createSequence(_letters[letterIndex]));
            }

            return sequence;
        }
    }
}
