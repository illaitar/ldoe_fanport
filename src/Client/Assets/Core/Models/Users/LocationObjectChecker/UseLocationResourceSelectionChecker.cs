// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseLocationResourceSelectionChecker
using System.Collections.Generic;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseLocationResourceSelectionChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606bdd0
        public UseLocationResourceSelectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606bdd4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return ((ResourceObjectModel)target).CanUse(context, owner);
        }
    }
}
