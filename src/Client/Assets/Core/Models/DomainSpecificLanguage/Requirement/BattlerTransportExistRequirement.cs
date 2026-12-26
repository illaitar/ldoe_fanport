// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BattlerTransportExistRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class BattlerTransportExistRequirement : Requirement
    {
        private readonly string _transport_id;

        // PORTED_RVA: 0x475054c
        public BattlerTransportExistRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _transport_id = descrNode.GetString("transport_id", "");
        }

        // PORTED_RVA: 0x4750600
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return !entity.Context.Player.NewMercenaries.Transports.Get(_transport_id).IsLeft;
        }
    }
}
