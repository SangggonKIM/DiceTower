using System;
using DG.Tweening;
using UnityEngine;

namespace Game.UI
{
    // 입력칸 두 개와 버튼이 연기와 함께 주사위로 바뀌어 통 바닥에 떨어진다.
    public sealed class LoginFormDiceView : MonoBehaviour
    {
        [Serializable]
        private sealed class FormRow
        {
            [SerializeField] private RectTransform _source;
            [SerializeField] private OneShotFlipbookView[] _puffs;
            [SerializeField] private LoginDieView[] _dice;
            [SerializeField] private float _dieSpacing = 132f;

            public OneShotFlipbookView[] Puffs
            {
                get { return _puffs; }
            }

            public LoginDieView[] Dice
            {
                get { return _dice; }
            }

            public Vector2 StartPositionOf(int dieIndex, Transform diceParent)
            {
                float offsetFromCenter = dieIndex - (_dice.Length - 1) * 0.5f;
                return (Vector2)diceParent.InverseTransformPoint(_source.position) + Vector2.right * (offsetFromCenter * _dieSpacing);
            }
        }

        [SerializeField] private GameObject _form;
        [SerializeField] private FormRow[] _rows;
        [Tooltip("0이면 세 줄이 연기 소리의 타격에 한꺼번에 사라진다.")]
        [SerializeField] private float _rowInterval;
        [SerializeField] private float _formHideDelay;
        [SerializeField] private float _dropHeight = 150f;
        [SerializeField] private float _dropSeconds = 0.85f;
        [SerializeField] private float _dieInterval = 0.04f;

        private float LastRowCoveredTime
        {
            get { return _formHideDelay + (_rows.Length - 1) * _rowInterval; }
        }

        public Sequence CreateTransformSequence()
        {
            Sequence sequence = DOTween.Sequence();
            int dieOrder = 0;
            for (int rowIndex = 0; rowIndex < _rows.Length; rowIndex++)
            {
                FormRow row = _rows[rowIndex];
                InsertPuffs(sequence, rowIndex);
                for (int dieIndex = 0; dieIndex < row.Dice.Length; dieIndex++)
                {
                    float startTime = _formHideDelay + _rows.Length * _rowInterval + dieOrder * _dieInterval;
                    sequence.Insert(startTime, row.Dice[dieIndex].CreateDropTween(row.StartPositionOf(dieIndex, transform), _dropHeight, _dropSeconds));
                    dieOrder++;
                }
            }

            sequence.InsertCallback(LastRowCoveredTime, () => _form.SetActive(false));
            return sequence;
        }

        public Sequence CreateRestoreSequence()
        {
            Sequence sequence = DOTween.Sequence();
            for (int rowIndex = 0; rowIndex < _rows.Length; rowIndex++)
            {
                InsertPuffs(sequence, rowIndex);
            }

            sequence.InsertCallback(LastRowCoveredTime, RestoreForm);
            return sequence;
        }

        private void InsertPuffs(Sequence sequence, int rowIndex)
        {
            foreach (OneShotFlipbookView puff in _rows[rowIndex].Puffs)
            {
                sequence.Insert(rowIndex * _rowInterval, puff.CreateBurstTween());
            }
        }

        private void RestoreForm()
        {
            foreach (FormRow row in _rows)
            {
                foreach (LoginDieView die in row.Dice)
                {
                    die.Hide();
                }
            }

            _form.SetActive(true);
        }
    }
}
