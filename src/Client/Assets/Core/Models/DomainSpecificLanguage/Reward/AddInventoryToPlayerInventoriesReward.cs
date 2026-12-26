// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddInventoryToPlayerInventoriesReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddInventoryToPlayerInventoriesReward : Reward
    {
        private readonly string _addInventory;
        private readonly string _playerInventory;

        // PORTED_RVA: 0x46d2e70
        public AddInventoryToPlayerInventoriesReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _addInventory = descrNode.GetString("add_inventory", "");
            _playerInventory = descrNode.GetString("player_inventory", "");
        }

        // PORTED_RVA: 0x46d2f40
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Context.Player.PlayerInventories.Get(_playerInventory);
            inventories.AddInventory(new Inventory(entity, _addInventory, inventories.InventoryParts.Count, entity.Context.References.Inventories[_addInventory], inventories.Owned, new Dictionary<string, object>()));
            return new EmptyRewardResult(Type);
        }
    }
}
