// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.PlayerInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.PlayerInventories;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class PlayerInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<string> _inventories;

        // PORTED_RVA: 0x4747ed0
        public PlayerInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _inventories = descrNode.GetStringList("inventories");
        }

        // PORTED_RVA: 0x4747f5c
        // PORTED_RVA: 0x4748048
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            PlayerInventoriesModel playerInventories = entity.Context.Player.PlayerInventories;
            foreach (string inventoryId in _inventories)
            {
                if (playerInventories.TryGetInventory(inventoryId, out IInventories inventory))
                {
                    yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.PlayerInventories, inventory, entity.Context.Player);
                }
            }
        }
    }
}
