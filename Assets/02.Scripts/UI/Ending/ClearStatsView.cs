using System;
using System.Globalization;
using DG.Tweening;
using Game.Common;
using Game.Core;
using UnityEngine;

namespace Game.UI
{
    // GAME CLEAR 창: 창이 떨어지고, 통계가 당첨금처럼 한 줄씩 올라간 뒤, 코인이 터지며 KEEP ROLLING 버튼이 튀어나온다.
    public sealed class ClearStatsView : MonoBehaviour
    {
        [SerializeField] private PopupMotionView _motion;
        [Tooltip("PLAY TIME, ROLLS, BEST ROLL, DICE, EARNED 차례로.")]
        [SerializeField] private ClearStatRowView[] _rows;
        [SerializeField] private RectTransform _keepRollingButton;
        [SerializeField] private LootLampsView _lamps;
        [SerializeField] private LootCoinFountain _coins;
        [SerializeField] private SfxData _rowSfx;
        [SerializeField] private PitchLadderData _rowLadder;
        [SerializeField] private SfxData _finishSfx;
        [SerializeField, Min(0f)] private float _firstRowDelay = 0.4f;
        [SerializeField, Min(0.01f)] private float _rowInterval = 0.22f;
        [SerializeField, Min(0f)] private float _finishDelay = 0.45f;
        [SerializeField, Min(0.01f)] private float _buttonSeconds = 0.45f;
        [SerializeField, Min(0)] private int _coinCount = 48;

        private ISfxPlayer _sfxPlayer;
        private Sequence _revealing;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void Show(ClearSummary summary)
        {
            gameObject.SetActive(true);
            _motion.PlayEnter();
            _keepRollingButton.localScale = Vector3.zero;
            Func<float, string>[] descriptions =
            {
                progress => FormatPlayTime(summary.PlayTimeSeconds * progress),
                progress => FormatCount(summary.RollCount * progress),
                progress => NumberFormatter.Format(summary.BestRollGold * progress),
                progress => FormatCount(summary.DiceCount * progress),
                progress => NumberFormatter.Format(summary.TotalEarnedGold * progress),
            };

            _revealing?.Kill();
            _revealing = DOTween.Sequence().SetUpdate(true);
            for (int rowIndex = 0; rowIndex < _rows.Length; rowIndex++)
            {
                int rowOrder = rowIndex;
                float rowTime = _firstRowDelay + (rowIndex * _rowInterval);
                _rows[rowIndex].Hide();
                _revealing.InsertCallback(rowTime, () => _sfxPlayer.PlaySfx(_rowSfx, _rowLadder.ShapeAtStep(rowOrder)));
                _revealing.Insert(rowTime, _rows[rowIndex].CreateReveal(descriptions[rowIndex]));
            }

            float finishTime = _firstRowDelay + ((_rows.Length - 1) * _rowInterval) + _finishDelay;
            _revealing.InsertCallback(finishTime, Celebrate);
            _revealing.Insert(finishTime, _keepRollingButton.DOScale(1f, _buttonSeconds).SetEase(Ease.OutBack));
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        private void Celebrate()
        {
            _sfxPlayer.PlaySfx(_finishSfx);
            _lamps.BlinkAll();
            _coins.Burst(_coinCount);
        }

        private static string FormatPlayTime(double playTimeSeconds)
        {
            TimeSpan playTime = TimeSpan.FromSeconds(playTimeSeconds);
            return $"{(int)playTime.TotalHours:D2}:{playTime.Minutes:D2}:{playTime.Seconds:D2}";
        }

        private static string FormatCount(float count)
        {
            return Mathf.RoundToInt(count).ToString(CultureInfo.InvariantCulture);
        }

        private void OnDisable()
        {
            _revealing?.Kill();
        }
    }
}
