// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportToBuildingChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportToBuildingChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6069610
        public TransportToBuildingChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6069614
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return owner is TransportModel;
        }
    }
}
