// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.ResourceToTransportChecker
using System.Collections.Generic;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class ResourceToTransportChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6064d6c
        public ResourceToTransportChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6064d70
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target is TransportModel && owner is ResourceObjectModel;
        }
    }
}
