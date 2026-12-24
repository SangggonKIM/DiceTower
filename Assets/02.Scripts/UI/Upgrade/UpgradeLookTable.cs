using System;
using UnityEngine;

namespace Game.UI
{
    [CreateAssetMenu(fileName = "upgrade_looks", menuName = "DiceTower/UI/Upgrade Look Table")]
    public sealed class UpgradeLookTable : ScriptableObject
    {
        [SerializeField] private UpgradeLook[] _looks = Array.Empty<UpgradeLook>();

        // 꾸밈을 정하지 않은 강화는 null. 소품 없이 이름·레벨·가격만 보인다.
        public UpgradeLook FindLook(string upgradeId)
        {
            return Array.Find(_looks, look => look.UpgradeId == upgradeId);
        }
    }
}
