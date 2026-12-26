// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CanArriveOnBikeChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CanArriveOnBikeChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6054520
        public CanArriveOnBikeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6054524
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            TransportModel transport = (TransportModel)target;
            return transport.FuelCached > 0.0 && transport.Fuel.GetAmount() > 0.0;
        }
    }
}
