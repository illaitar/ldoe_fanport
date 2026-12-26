// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.StaticObjectToTransportChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class StaticObjectToTransportChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6067ce0
        public StaticObjectToTransportChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6067ce4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target is TransportModel;
        }
    }
}
