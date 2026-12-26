// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddInventoryReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddInventoryReward : Reward
    {
        private readonly string _inventory;
        private readonly string _inventoriesKey;

        // PORTED_RVA: 0x46d2a30
        public AddInventoryReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _inventoriesKey = descrNode.GetString("inventories_key", "inventories");
        }

        // PORTED_RVA: 0x46d2b14
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Get<IInventories>(_inventoriesKey);
            inventories.AddInventory(new Inventory(entity, _inventory, inventories.InventoryParts.Count, References.Instance.Inventories[_inventory], inventories.Owned, new Dictionary<string, object>()));
            return new EmptyRewardResult(Type);
        }
    }
}
