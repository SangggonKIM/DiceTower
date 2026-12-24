using UnityEngine;

namespace Game.Ingame
{
    [CreateAssetMenu(fileName = "dice_glows", menuName = "DiceTower/Dice/Dice Glow Table")]
    public sealed class DiceGlowTable : ScriptableObject
    {
        [Tooltip("첫 줄은 목록에 없는 희귀도에도 쓴다.")]
        [SerializeField] private DiceGlow[] _glows;

        public DiceGlow FindGlow(string rarity)
        {
            foreach (DiceGlow glow in _glows)
            {
                if (glow.Rarity == rarity)
                {
                    return glow;
                }
            }

            return _glows[0];
        }
    }
}
