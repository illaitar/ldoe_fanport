// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.BoolPropertyChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class BoolPropertyChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605047c
        public BoolPropertyChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6050480
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return owner.GetProperty<BoolProperty>("drawn").Value;
        }
    }
}
