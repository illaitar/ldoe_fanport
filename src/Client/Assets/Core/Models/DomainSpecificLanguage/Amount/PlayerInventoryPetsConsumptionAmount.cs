// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerInventoryPetsConsumptionAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.PlayerInventories;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerInventoryPetsConsumptionAmount : InventoryPetsConsumptionAmount
    {
        private readonly string _inventories;

        // PORTED_RVA: 0x47e0380
        public PlayerInventoryPetsConsumptionAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventories = descrNode.GetString("inventories", string.Empty);
        }

        // PORTED_RVA: 0x47e040c
        protected override IInventories GetInventories(IEntity entity, IArguments arguments)
        {
            return arguments.GetEntity("player").Get<PlayerInventoriesModel>("player_inventories").Get(_inventories);
        }
    }
}
