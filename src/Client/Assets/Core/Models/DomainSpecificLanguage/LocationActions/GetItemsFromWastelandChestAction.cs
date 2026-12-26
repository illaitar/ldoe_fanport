// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.GetItemsFromWastelandChestAction
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class GetItemsFromWastelandChestAction : UseWastelandChestAction
    {
        // PORTED_RVA: 0x455fd8c
        public GetItemsFromWastelandChestAction(UseSyncNakedChestActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x455fd94
        protected override void OnStart()
        {
            SwapInventoriesItems(_equipItemsStorage, _characterEquip);
            SwapInventoriesItems(_itemsStorage, _characterInventory);
            Complete();
        }
    }
}
