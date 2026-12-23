using System;
using UnityEngine;

namespace Game.Ingame
{
    // 기획서 8절 구매 연출: 덮개가 열리면 주사위가 좌우 슈트를 번갈아 굴러 들어온다. 값은 프로토타입 CONFIG(통 px x 0.024).
    [Serializable]
    public sealed class DiceChuteSettings
    {
        [SerializeField] private Vector2 _chuteTopOffsetFromTubCorner = new Vector2(0.888f, -0.288f);
        [SerializeField] private float _rideHeightPerDieSize = 0.55f;
        [SerializeField] private float _chuteSeconds = 0.28f;
        [SerializeField] private float _entryIntervalSeconds = 0.08f;

        // Genesis처럼 한꺼번에 많이 들어올 때 전체 입장이 이 시간을 넘지 않도록 간격을 줄인다.
        [SerializeField] private float _maxEntrySeconds = 2f;
        [SerializeField] private float _lidSeconds = 0.22f;
        [SerializeField] private float _closeDelaySeconds = 0.35f;
        [SerializeField] private float _entrySpeedMin = 2.88f;
        [SerializeField] private float _entrySpeedMax = 4.8f;
        [SerializeField] private float _entryUpSpeedMin = -0.24f;
        [SerializeField] private float _entryUpSpeedMax = 0.96f;
        [SerializeField] private float _entrySpinMin = 6f;
        [SerializeField] private float _entrySpinMax = 12f;
        [SerializeField] private Vector2 _waitingPosition = new Vector2(0f, 50f);

        public Vector2 ChuteTopOffsetFromTubCorner
        {
            get { return _chuteTopOffsetFromTubCorner; }
        }

        public float RideHeightPerDieSize
        {
            get { return _rideHeightPerDieSize; }
        }

        public float ChuteSeconds
        {
            get { return _chuteSeconds; }
        }

        public float EntryIntervalSeconds
        {
            get { return _entryIntervalSeconds; }
        }

        public float MaxEntrySeconds
        {
            get { return _maxEntrySeconds; }
        }

        public float LidSeconds
        {
            get { return _lidSeconds; }
        }

        public float CloseDelaySeconds
        {
            get { return _closeDelaySeconds; }
        }

        public Vector2 WaitingPosition
        {
            get { return _waitingPosition; }
        }

        public float RollEntrySpeed()
        {
            return UnityEngine.Random.Range(_entrySpeedMin, _entrySpeedMax);
        }

        public float RollEntryUpSpeed()
        {
            return UnityEngine.Random.Range(_entryUpSpeedMin, _entryUpSpeedMax);
        }

        public float RollEntrySpin()
        {
            return UnityEngine.Random.Range(_entrySpinMin, _entrySpinMax);
        }
    }
}
