// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CanArriveOnSpeedboatChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CanArriveOnSpeedboatChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x60545a8
        public CanArriveOnSpeedboatChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60545ac
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            TransportModel transport = (TransportModel)target;
            return transport.HasFuel() && !transport.IsBroken();
        }
    }
}
