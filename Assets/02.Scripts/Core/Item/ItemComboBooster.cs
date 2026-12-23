using System.Collections.Generic;
using Game.Data;

namespace Game.Core
{
    // 족보 아이템: RAINBOW(1~6이 모두 나오면 전부 × Value) 다음 KING'S COMBO(가장 큰 줄 × Value).
    public sealed class ItemComboBooster
    {
        public List<ComboHit> BoostCombos(List<ComboHit> combos, DiceFaceCounts faceCounts, ItemModifiers items, List<ItemTrigger> itemTriggers)
        {
            if (combos.Count == 0)
            {
                return combos;
            }

            var boosted = new List<ComboHit>(combos);
            ItemRow allFaces = items.AllFacesCombo;
            if (allFaces != null && HasAllFaces(faceCounts))
            {
                for (int comboIndex = 0; comboIndex < boosted.Count; comboIndex++)
                {
                    boosted[comboIndex] = Multiply(boosted[comboIndex], allFaces.Value);
                }

                itemTriggers.Add(new ItemTrigger(allFaces));
            }

            ItemRow topCombo = items.TopCombo;
            if (topCombo != null)
            {
                int topIndex = FindTopComboIndex(boosted);
                boosted[topIndex] = Multiply(boosted[topIndex], topCombo.Value);
                itemTriggers.Add(new ItemTrigger(topCombo));
            }

            return boosted;
        }

        private static bool HasAllFaces(DiceFaceCounts faceCounts)
        {
            for (int face = DiceFaceCounts.MinFace; face <= DiceFaceCounts.MaxFace; face++)
            {
                if (faceCounts.CountOf(face) == 0)
                {
                    return false;
                }
            }

            return true;
        }

        private static int FindTopComboIndex(List<ComboHit> combos)
        {
            int topIndex = 0;
            for (int comboIndex = 1; comboIndex < combos.Count; comboIndex++)
            {
                if (combos[comboIndex].Bonus > combos[topIndex].Bonus)
                {
                    topIndex = comboIndex;
                }
            }

            return topIndex;
        }

        private static ComboHit Multiply(ComboHit combo, double multiplier)
        {
            return new ComboHit(combo.Combo, combo.HitCount, combo.Bonus * multiplier);
        }
    }
}
