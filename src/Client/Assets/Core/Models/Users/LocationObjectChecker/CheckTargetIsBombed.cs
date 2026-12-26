// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CheckTargetIsBombed
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CheckTargetIsBombed : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055bec
        public CheckTargetIsBombed(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6055bf0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target.GetProperty<BoolProperty>("is_bombed").Value;
        }
    }
}
