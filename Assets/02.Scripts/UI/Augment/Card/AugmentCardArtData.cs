using System;
using UnityEngine;

namespace Game.UI
{
    // 증강 Id로 카드 그림을 찾는다. 증강 테이블은 서버의 JSON이라 스프라이트를 담을 수 없어서 따로 둔다.
    [CreateAssetMenu(fileName = "augment_card_arts", menuName = "DiceTower/Augment/Card Arts")]
    public sealed class AugmentCardArtData : ScriptableObject
    {
        [SerializeField] private AugmentCardArt[] _arts = Array.Empty<AugmentCardArt>();

        // 그림이 없는 증강은 false. 부르는 쪽이 기존 카드로 보여 준다.
        public bool TryFindArt(string augmentId, out AugmentCardArt foundArt)
        {
            foreach (AugmentCardArt art in _arts)
            {
                if (art.AugmentId == augmentId && art.CardSprite != null)
                {
                    foundArt = art;
                    return true;
                }
            }

            foundArt = null;
            return false;
        }
    }
}
