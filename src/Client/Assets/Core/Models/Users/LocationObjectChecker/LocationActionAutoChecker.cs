// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LocationActionAutoChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LocationActionAutoChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605c138
        public LocationActionAutoChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605c13c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.Player.PerkSlots["left"].CheckUsePerk(context.Player);
        }
    }
}
