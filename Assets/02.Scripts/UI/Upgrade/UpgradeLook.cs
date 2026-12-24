using System;
using System.Globalization;
using Game.Common;
using Game.Data;
using UnityEngine;

namespace Game.UI
{
    // 강화 하나를 베팅판 칸에 어떻게 보일지: 짧은 설명, 소품, 소품이 반응할 때의 소리.
    [Serializable]
    public sealed class UpgradeLook
    {
        [Tooltip("UpgradeTable의 Id.")]
        [SerializeField] private string _upgradeId;
        [Tooltip("{0} 자리에 테이블의 ValuePerLevel이 들어간다. 예: 골드 x{0:0.##}, 희귀도 +{0:0%}")]
        [SerializeField] private string _shortDescriptionFormat;
        [SerializeField] private UpgradePropView _propPrefab;
        [SerializeField] private SfxData _reactionSfx;
        [SerializeField, Range(0f, 1f)] private float _reactionVolume = 0.6f;

        public string UpgradeId
        {
            get { return _upgradeId; }
        }

        public UpgradePropView PropPrefab
        {
            get { return _propPrefab; }
        }

        public SfxData ReactionSfx
        {
            get { return _reactionSfx; }
        }

        public float ReactionVolume
        {
            get { return _reactionVolume; }
        }

        public string DescribeShortly(UpgradeRow upgrade)
        {
            return string.Format(CultureInfo.InvariantCulture, _shortDescriptionFormat, upgrade.ValuePerLevel);
        }
    }
}
