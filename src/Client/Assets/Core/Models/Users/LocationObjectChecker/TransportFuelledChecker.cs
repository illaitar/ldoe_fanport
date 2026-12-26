// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportFuelledChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportFuelledChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606949c
        public TransportFuelledChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60694a0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            TransportModel transport = GetTransport(target);
            if (transport == null)
            {
                return false;
            }
            return transport.HasFuel();
        }

        // PORTED_RVA: 0x60694c4
        private TransportModel GetTransport(ILocationObject target)
        {
            if (target is TransportModel transportModel)
            {
                return transportModel;
            }
            if (target is TransportUsePointModel transportUsePointModel)
            {
                return transportUsePointModel.TransportModel;
            }
            return null;
        }
    }
}
