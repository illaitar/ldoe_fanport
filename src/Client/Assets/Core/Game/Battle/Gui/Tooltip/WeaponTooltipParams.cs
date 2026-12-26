// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.WeaponTooltipParams
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class WeaponTooltipParams : TooltipParams
    {
        public string UnderText;
        public WeaponInventoryStack Weapon;

        // PORTED_RVA: 0x4c93ddc
        public WeaponTooltipParams()
        {
            UnderText = string.Empty;
        }
    }
}
