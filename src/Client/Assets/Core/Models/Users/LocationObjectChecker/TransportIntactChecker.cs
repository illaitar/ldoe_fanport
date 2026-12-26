// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportIntactChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportIntactChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606957c
        public TransportIntactChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6069580
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !((TransportModel)target).IsBroken();
        }
    }
}
