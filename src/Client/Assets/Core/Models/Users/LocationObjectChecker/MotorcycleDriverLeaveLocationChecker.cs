// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.MotorcycleDriverLeaveLocationChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class MotorcycleDriverLeaveLocationChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605e640
        public MotorcycleDriverLeaveLocationChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605e644
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is TransportModel transport && transport.Driver != null)
            {
                return !transport.Driver.IsDead;
            }
            return false;
        }
    }
}
