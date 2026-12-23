using Game.Data;

namespace Game.Core
{
    // 새 주사위 효과는 생성자에 한 줄 추가한다.
    public sealed class DiceEffectRegistry : TableEffectRegistry<DiceEffect>
    {
        public DiceEffectRegistry()
        {
            Register(DiceEffects.None, new NoDiceEffect());
            Register(DiceEffects.Explosive, new ExplosiveDiceEffect());
            Register(DiceEffects.Genesis, new GenesisDiceEffect());
        }

        public DiceEffect FindEffect(DiceRow dice)
        {
            return FindRegisteredEffect(dice.Effect, dice.Id);
        }
    }
}
