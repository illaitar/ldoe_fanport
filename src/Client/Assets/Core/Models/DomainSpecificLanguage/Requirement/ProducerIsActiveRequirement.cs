// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ProducerIsActiveRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ProducerIsActiveRequirement : Requirement
    {
        private readonly string _producerId;

        // PORTED_RVA: 0x4772c30
        public ProducerIsActiveRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _producerId = descrNode.GetString("producer_id", "");
        }

        // PORTED_RVA: 0x4772ce0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.ProducerManager.IsAnyRunning(_producerId);
        }
    }
}
