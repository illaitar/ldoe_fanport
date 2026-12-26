// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseLocationCampfireChecker
using System.Collections.Generic;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseLocationCampfireChecker : BoundsDistanceChecker
    {
        // PORTED_RVA: 0x606bd0c
        public UseLocationCampfireChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606bd10
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (base.OnCheck(context, owner, target, reasoner) && target != null)
            {
                return !((LocationCampfire)target).Check();
            }
            return false;
        }
    }
}
