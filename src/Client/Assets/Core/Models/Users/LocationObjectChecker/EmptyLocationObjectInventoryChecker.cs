// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.EmptyLocationObjectInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class EmptyLocationObjectInventoryChecker : LocationObjectCheckerBase
    {
        private readonly string _inventoryKind;

        // PORTED_RVA: 0x6058a0c
        public EmptyLocationObjectInventoryChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _inventoryKind = descrNode.GetString("inventory_kind", "default");
        }

        // PORTED_RVA: 0x6058aa8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IInventories inventory = LocationObjectInventoryExtensions.GetInventory(target, context.LocationModel, _inventoryKind);
            return inventory == null || inventory.IsEmpty();
        }
    }
}
