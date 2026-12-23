using System;
using DG.Tweening;
using Game.Common;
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
        [SerializeField] private ScreenShakeView _screenShake;
        [SerializeField] private SfxData _sevenSfx;
        [SerializeField] private SfxData _chordSfx;
        [SerializeField] private SfxSyncTimings _syncTimings;
        [SerializeField] private float _hopHeight = 30f;
        [SerializeField] private float _hopSeconds = 0.3f;
        [SerializeField] private float _flashSeconds = 0.32f;
        [SerializeField] private float _starInterval = 0.12f;
        [SerializeField] private float _shudderWidth = 12f;
        [SerializeField] private float _shudderSwings = 4f;
        [SerializeField] private float _shudderSeconds = 0.5f;

        private ISfxPlayer _sfxPlayer;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        private void Awake()
        {
            HideHalos();
        }

        public void HideHalos()
        {
            foreach (NumberDie numberDie in _numberDice)
            {
                SetHaloAlpha(numberDie.Halo, 0f);
            }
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

        // 뚜껑이 열리는 동안 돌던 주사위가 하나씩 7로 멈추고, 마지막 7에서 화음·화면 흔들림·번쩍임이 함께 터진다.
        public Sequence CreateLuckySevenSequence(float firstStopTime)
        {
            LuckySevenTimings timings = _syncTimings.LuckySeven;
            Sequence sequence = DOTween.Sequence();
            sequence.InsertCallback(0f, RollOtherDice);
            float lastStopTime = firstStopTime;
            for (int sevenIndex = 0; sevenIndex < _numberDice.Length; sevenIndex++)
            {
                SfxCue stop = timings.StopAt(sevenIndex);
                lastStopTime = firstStopTime + stop.Seconds;
                InsertSevenStop(sequence, _numberDice[sevenIndex], lastStopTime);
                sequence.InsertSfx(lastStopTime, _sfxPlayer, _sevenSfx, stop.ShapeOf(_sevenSfx));
            }

            InsertJackpotHit(sequence, lastStopTime);
            return sequence;
        }

        private void InsertSevenStop(Sequence sequence, NumberDie numberDie, float stopTime)
        {
            sequence.Insert(0f, numberDie.Die.CreateTumbleTween(stopTime));
            sequence.InsertCallback(stopTime, numberDie.Die.ShowLuckySeven);
            sequence.Insert(stopTime, numberDie.Die.CreateStopBounceTween(_hopHeight, _hopSeconds));
            sequence.Insert(stopTime, ValueTween.Create(0f, 1f, _hopSeconds * HaloFadeRatio, alpha => SetHaloAlpha(numberDie.Halo, alpha)));
        }

        private void InsertJackpotHit(Sequence sequence, float hitTime)
        {
            sequence.InsertSfx(hitTime, _sfxPlayer, _chordSfx, _syncTimings.LuckySeven.ChordShapeOf(_chordSfx));
            sequence.Insert(hitTime, _screenShake.CreateShakeTween());
            foreach (NumberDie numberDie in _numberDice)
            {
                sequence.Insert(hitTime, numberDie.Die.CreateFlashTween(_flashSeconds));
                for (int starIndex = 0; starIndex < numberDie.Stars.Length; starIndex++)
                {
                    sequence.Insert(hitTime + (starIndex * _starInterval), numberDie.Stars[starIndex].CreatePlayTween());
                }
            }
        }

        private static void SetHaloAlpha(Image halo, float alpha)
        {
            Color color = halo.color;
            color.a = alpha;
            halo.color = color;
        }
    }
}
