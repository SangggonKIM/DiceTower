using System;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 8절 구매 연출: 골드 패널 두 개의 밑 덮개가 열리면 주사위가 번갈아 통으로 떨어진다.
    [Serializable]
    public sealed class DiceHatchSettings
    {
        [Tooltip("TOTAL GOLD 패널 밑 덮개의 가운데.")]
        [SerializeField] private Vector2 _leftHatchPosition = new Vector2(-3.24f, 3.9f);
        [Tooltip("THIS ROLL 패널 밑 덮개의 가운데.")]
        [SerializeField] private Vector2 _rightHatchPosition = new Vector2(3.05f, 3.9f);
        [SerializeField] private float _sideSpread = 0.28f;
        [SerializeField] private float _fallSeconds = 0.34f;
        [SerializeField] private float _entryIntervalSeconds = 0.08f;

        // Genesis처럼 한꺼번에 많이 들어올 때 전체 입장이 이 시간을 넘지 않도록 간격을 줄인다.
        [SerializeField] private float _maxEntrySeconds = 2f;
        [SerializeField] private float _hatchSeconds = 0.22f;
        [SerializeField] private float _closeDelaySeconds = 0.35f;
        [Tooltip("덮개가 통 양옆에 있어서, 가운데 쪽으로 밀어 줘야 구석에만 쌓이지 않는다.")]
        [SerializeField] private float _entryInwardSpeedMin = 0.5f;
        [SerializeField] private float _entryInwardSpeedMax = 6f;
        [SerializeField] private float _entrySpinMin = 4f;
        [SerializeField] private float _entrySpinMax = 12f;
        [SerializeField] private Vector2 _waitingPosition = new Vector2(0f, 50f);

        public float FallSeconds
        {
            get { return _fallSeconds; }
        }

        public float EntryIntervalSeconds
        {
            get { return _entryIntervalSeconds; }
        }

        public float MaxEntrySeconds
        {
            get { return _maxEntrySeconds; }
        }

        public float HatchSeconds
        {
            get { return _hatchSeconds; }
        }

        public float CloseDelaySeconds
        {
            get { return _closeDelaySeconds; }
        }

        public Vector2 WaitingPosition
        {
            get { return _waitingPosition; }
        }

        public Vector2 RollDropPosition(bool isLeft)
        {
            Vector2 hatch = isLeft ? _leftHatchPosition : _rightHatchPosition;
            return hatch + new Vector2(UnityEngine.Random.Range(-_sideSpread, _sideSpread), 0f);
        }

        public float RollEntryInwardSpeed()
        {
            return UnityEngine.Random.Range(_entryInwardSpeedMin, _entryInwardSpeedMax);
        }

        public float RollEntrySpin()
        {
            float spin = UnityEngine.Random.Range(_entrySpinMin, _entrySpinMax);
            return UnityEngine.Random.value < 0.5f ? -spin : spin;
        }
    }
}
