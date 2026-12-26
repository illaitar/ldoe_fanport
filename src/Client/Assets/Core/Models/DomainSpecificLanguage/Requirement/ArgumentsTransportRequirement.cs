// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ArgumentsTransportRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ArgumentsTransportRequirement : Requirement
    {
        private readonly HashSet<string> _acceptableTransportIds;
        private readonly HashSet<string> _requiredModules;
        private readonly string _argumentId;

        // PORTED_RVA: 0x474f288
        public ArgumentsTransportRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _acceptableTransportIds = descrNode.GetHashSet<string>("acceptable_transport_ids");
            _requiredModules = descrNode.GetHashSet<string>("required_modules");
            _argumentId = descrNode.GetString("argument", "target");
        }

        // PORTED_RVA: 0x474f3c0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return false;
            }
            (bool found, TransportModel transport) = arguments.TryGet<TransportModel>(_argumentId);
            if (!found)
            {
                return false;
            }
            if (_acceptableTransportIds.Count != 0 && !_acceptableTransportIds.Contains(transport.Id))
            {
                return false;
            }
            if (_requiredModules.Count == 0)
            {
                return true;
            }
            return transport.ModuleBox.ContainsAnyId(_requiredModules);
        }
    }
}
