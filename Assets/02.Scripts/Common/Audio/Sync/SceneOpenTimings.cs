using System;
using UnityEngine;

namespace Game.Common
{
    [Serializable]
    public sealed class SceneOpenTimings
    {
        [Tooltip("로딩이 끝나고 원이 열리기 전까지 화면을 검게 두는 시간.")]
        [SerializeField, Min(0f)] private float _blackSeconds = 0.12f;
        [Tooltip("원이 다 열리는 데 걸리는 시간. 다 열리는 순간이 소리의 타격(SfxData의 Hit Seconds)과 겹친다.")]
        [SerializeField, Min(0.1f)] private float _openSeconds = 0.48f;

        public float BlackSeconds
        {
            get { return _blackSeconds; }
        }

        public float OpenSeconds
        {
            get { return _openSeconds; }
        }
    }
}
