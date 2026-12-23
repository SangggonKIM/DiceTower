namespace Game.Core
{
    public interface IUpgradeModifierSource
    {
        UpgradeModifiers CalculateModifiers();
    }
}
