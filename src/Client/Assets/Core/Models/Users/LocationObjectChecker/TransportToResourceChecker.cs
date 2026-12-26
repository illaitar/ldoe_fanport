// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportToResourceChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportToResourceChecker : LocationObjectCheckerBase
    {
        private readonly HashSet<string> _acceptableTransportIds;
        private readonly HashSet<string> _requiredModules;

        // PORTED_RVA: 0x606994c
        public TransportToResourceChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _acceptableTransportIds = descrNode.GetHashSet<string>("acceptable_transport_ids");
            _requiredModules = descrNode.GetHashSet<string>("required_modules");
        }

        // PORTED_RVA: 0x6069a18
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is TransportModel transportModel)
            {
                if (!_acceptableTransportIds.Contains(transportModel.Id))
                {
                    return false;
                }
                if (_requiredModules.Count == 0)
                {
                    return true;
                }
                return transportModel.ModuleBox.ContainsAnyId(_requiredModules);
            }
            return false;
        }
    }
}
