// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.PutItemsToWastelandChestAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class PutItemsToWastelandChestAction : UseWastelandChestAction
    {
        // PORTED_RVA: 0x45936c4
        public PutItemsToWastelandChestAction(
            UseSyncNakedChestActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
        }

        // PORTED_RVA: 0x45936cc
        protected override void OnStart()
        {
            SwapInventoriesItems(_characterInventory, _itemsStorage);
            SwapInventoriesItems(_characterEquip, _equipItemsStorage);
            Complete();
        }
    }
}
