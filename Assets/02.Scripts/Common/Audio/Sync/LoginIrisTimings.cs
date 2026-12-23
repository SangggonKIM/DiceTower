using System;
using UnityEngine;

namespace Game.Common
{
    [Serializable]
    public sealed class LoginIrisTimings
    {
        [Tooltip("소리 시작부터 화면이 완전히 검게 될 때까지.")]
        [SerializeField, Min(0.1f)] private float _closeSeconds = 0.8f;
        [Tooltip("소리에 끝을 맺는 클릭이 없어서, 검어진 뒤 이만큼 조용히 둔다.")]
        [SerializeField, Min(0f)] private float _silentSeconds = 0.3f;

        public float CloseSeconds
        {
            get { return _closeSeconds; }
        }

        public float SilentSeconds
        {
            get { return _silentSeconds; }
        }
    }
}
