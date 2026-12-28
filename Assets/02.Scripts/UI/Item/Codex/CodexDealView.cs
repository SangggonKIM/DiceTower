using DG.Tweening;
using Game.Common;
using UnityEngine;

namespace Game.UI
{
    // 도감이 열릴 때 카드 더미에서 카드를 한 장씩 깔고 차례로 뒤집는다. 찾은 수만큼 전구가 함께 켜진다.
    public sealed class CodexDealView : MonoBehaviour
    {
        [SerializeField] private ItemCodexCellView[] _cells;
        [SerializeField] private CodexBulbRowView _bulbRow;
        [Tooltip("카드가 날아오기 시작하는 자리.")]
        [SerializeField] private RectTransform _deck;
        [SerializeField] private SfxData _dealSfx;
        [SerializeField] private SfxData _flipSfx;
        [SerializeField] private PitchLadderData _flipLadder;
        [SerializeField, Min(0f)] private float _firstDelay = 0.14f;
        [SerializeField, Min(0.01f)] private float _cardInterval = 0.032f;
        [SerializeField, Min(0.01f)] private float _travelSeconds = 0.24f;
        [SerializeField, Min(0.01f)] private float _flipSeconds = 0.2f;
        [Tooltip("몇 장마다 뒤집는 소리를 낼지. 장마다 내면 소리가 뭉친다.")]
        [SerializeField, Min(1)] private int _cardsPerFlipSound = 2;

        private ISfxPlayer _sfxPlayer;
        private Sequence _dealing;

        public void Construct(ISfxPlayer sfxPlayer)
        {
            _sfxPlayer = sfxPlayer;
        }

        public void Deal(int discoveredCount)
        {
            Stop();
            _dealing = DOTween.Sequence().SetUpdate(true);
            _dealing.InsertCallback(_firstDelay, () => _sfxPlayer.PlaySfx(_dealSfx));
            int flipSoundCount = Mathf.CeilToInt((float)_cells.Length / _cardsPerFlipSound);
            for (int cellIndex = 0; cellIndex < _cells.Length; cellIndex++)
            {
                float dealTime = _firstDelay + (cellIndex * _cardInterval);
                _dealing.Insert(dealTime, _cells[cellIndex].CreateDeal(_deck.position, _travelSeconds, _flipSeconds));
                if (cellIndex % _cardsPerFlipSound == 0)
                {
                    int flipSoundIndex = cellIndex / _cardsPerFlipSound;
                    _dealing.InsertCallback(
                        dealTime + _travelSeconds,
                        () => _sfxPlayer.PlaySfx(_flipSfx, _flipLadder.ShapeAtStep(flipSoundIndex, flipSoundCount)));
                }
            }

            _bulbRow.LightUpOneByOne(discoveredCount, _firstDelay + _travelSeconds, _cardInterval);
        }

        public void Stop()
        {
            _dealing?.Kill();
            foreach (ItemCodexCellView cell in _cells)
            {
                cell.FinishDeal();
            }
        }

        private void OnDestroy()
        {
            _dealing?.Kill();
        }
    }
}
