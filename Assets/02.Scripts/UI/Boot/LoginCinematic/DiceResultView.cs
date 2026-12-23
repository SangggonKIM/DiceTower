using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.UI
{
    public sealed class DiceResultView : MonoBehaviour
    {
        private const float HaloFadeRatio = 0.5f;

        [Serializable]
        private sealed class NumberDie
        {
            [SerializeField] private LoginDieView _die;
            [SerializeField] private Image _halo;
            [SerializeField] private OneShotFlipbookView[] _stars;

            public LoginDieView Die
            {
                get { return _die; }
            }

            public Image Halo
            {
                get { return _halo; }
            }

            public OneShotFlipbookView[] Stars
            {
                get { return _stars; }
            }
        }

        [SerializeField] private NumberDie[] _numberDice;
        [SerializeField] private LoginDieView[] _otherDice;
        [SerializeField] private float _hopHeight = 42f;
        [SerializeField] private float _hopSeconds = 0.3f;
        [SerializeField] private float _hopInterval = 0.16f;
        [SerializeField] private float _starInterval = 0.12f;
        [SerializeField] private float _shudderWidth = 12f;
        [SerializeField] private float _shudderSwings = 4f;
        [SerializeField] private float _shudderSeconds = 0.5f;

        private void Awake()
        {
            foreach (NumberDie numberDie in _numberDice)
            {
                SetHaloAlpha(numberDie.Halo, 0f);
            }
        }

        public void RollLuckySevens()
        {
            foreach (NumberDie numberDie in _numberDice)
            {
                numberDie.Die.ShowLuckySeven();
            }

            RollOtherDice();
        }

        public void RollNumber(int number)
        {
            int remaining = number;
            for (int dieIndex = _numberDice.Length - 1; dieIndex >= 0; dieIndex--)
            {
                _numberDice[dieIndex].Die.ShowDigit(remaining % 10);
                remaining /= 10;
            }

            RollOtherDice();
        }

        public Sequence CreateFailureSequence()
        {
            Sequence sequence = DOTween.Sequence();
            foreach (NumberDie numberDie in _numberDice)
            {
                sequence.Insert(0f, numberDie.Die.CreateShudderTween(_shudderWidth, _shudderSwings, _shudderSeconds));
            }

            return sequence;
        }

        private void RollOtherDice()
        {
            foreach (LoginDieView die in _otherDice)
            {
                die.ShowRandomPips();
            }
        }

        public Sequence CreateCelebrateSequence()
        {
            Sequence sequence = DOTween.Sequence();
            for (int dieIndex = 0; dieIndex < _numberDice.Length; dieIndex++)
            {
                NumberDie numberDie = _numberDice[dieIndex];
                float hopTime = dieIndex * _hopInterval;
                sequence.Insert(hopTime, numberDie.Die.CreateHopTween(_hopHeight, _hopSeconds));
                sequence.Insert(hopTime, ValueTween.Create(0f, 1f, _hopSeconds * HaloFadeRatio, alpha => SetHaloAlpha(numberDie.Halo, alpha)));
                for (int starIndex = 0; starIndex < numberDie.Stars.Length; starIndex++)
                {
                    sequence.Insert(hopTime + _hopSeconds + starIndex * _starInterval, numberDie.Stars[starIndex].CreatePlayTween());
                }
            }

            return sequence;
        }

        private static void SetHaloAlpha(Image halo, float alpha)
        {
            Color color = halo.color;
            color.a = alpha;
            halo.color = color;
        }
    }
}
