// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AnimateRideIncomingChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AnimateRideIncomingChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x604e500
        public AnimateRideIncomingChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x604e508
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target == null)
            {
                return false;
            }
            TransportModel transport = (TransportModel)target;
            return transport.HasFuel() && !transport.IsBroken();
        }
    }
}
