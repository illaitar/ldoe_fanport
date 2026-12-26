// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UnlockChestChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UnlockChestChecker : LootObjectChecker
    {
        // PORTED_RVA: 0x606236c
        public UnlockChestChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6069afc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !CheckForUnlocked(target);
        }
    }
}
