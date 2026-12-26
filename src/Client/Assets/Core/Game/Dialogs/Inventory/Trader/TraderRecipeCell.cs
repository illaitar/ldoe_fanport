// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.TraderRecipeCell
using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class TraderRecipeCell : RewardCell
    {
        // PORTED_RVA: 0x5090b40
        public void SetCurrentRecipeAmount(int value)
        {
            TraderRecipeCellContainer container = _container as TraderRecipeCellContainer;
            if (container == null)
            {
                return;
            }
            container.SetCurrentRecipeAmount(value, (int)_info.Amount);
        }

        // PORTED_RVA: 0x5094b38
        public TraderRecipeCell()
        {
        }
    }
}
