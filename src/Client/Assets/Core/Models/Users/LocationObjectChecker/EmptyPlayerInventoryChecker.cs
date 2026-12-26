// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.EmptyPlayerInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class EmptyPlayerInventoryChecker : LocationObjectCheckerBase
    {
        private readonly List<string> _inventoryIds;

        // PORTED_RVA: 0x6058b88
        public EmptyPlayerInventoryChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _inventoryIds = descrNode.GetStringList("inventory_ids");
        }

        // PORTED_RVA: 0x6058c04
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            foreach (string inventoryId in _inventoryIds)
            {
                if (!context.Player.PlayerInventories.Get(inventoryId).IsEmpty())
                {
                    return false;
                }
            }
            return true;
        }
    }
}
