// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.EmptyInventoryChecker
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class EmptyInventoryChecker : LocationObjectCheckerBase
    {
        private readonly List<string> _inventoryIds;

        // PORTED_RVA: 0x6058580
        public EmptyInventoryChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _inventoryIds = descrNode.GetStringList("inventory_ids");
        }

        // PORTED_RVA: 0x60585fc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            foreach (string inventoryId in _inventoryIds)
            {
                if (!owner.GetProperty<Inventories>(inventoryId).IsEmpty())
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x60587fc
        protected override void AddNotificationToReasoner(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner, string speech)
        {
            AddSpeechNotificationToReasoner(context, owner, target, reasoner, speech);
        }
    }
}
