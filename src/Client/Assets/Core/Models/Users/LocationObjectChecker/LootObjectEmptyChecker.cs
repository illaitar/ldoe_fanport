// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LootObjectEmptyChecker
using System.Collections.Generic;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LootObjectEmptyChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605d5cc
        public LootObjectEmptyChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605d5d0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target is LootObjectModel lootObject)
            {
                return lootObject.Inventories.IsEmpty();
            }
            return false;
        }
    }
}
