// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.CurrentTransportRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class CurrentTransportRequirement : Requirement
    {
        private readonly string _transport;

        // PORTED_RVA: 0x4757fa0
        public CurrentTransportRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _transport = descrNode.GetString("transport", "");
        }

        // PORTED_RVA: 0x4758054
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.Player.Transport.Current == _transport;
        }
    }
}
