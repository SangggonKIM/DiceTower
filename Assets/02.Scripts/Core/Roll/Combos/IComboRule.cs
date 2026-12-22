namespace Game.Core
{
    public interface IComboRule
    {
        ComboHit Evaluate(DiceFaceCounts faceCounts);
    }
}
