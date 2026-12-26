// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ConsumableResourceConsumed
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ConsumableResourceConsumed : Requirement
    {
        private string _resource;

        // PORTED_RVA: 0x4757098
        public ConsumableResourceConsumed(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x475714c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            ConsumableResource consumableResource = GetConsumableResource(entity);
            return Math.Abs(consumableResource.GetAmount() - consumableResource.Maximum) < 0.01f;
        }

        // PORTED_RVA: 0x47571fc
        private ConsumableResource GetConsumableResource(IEntity entity)
        {
            return entity.Get<IResourceCollection>("stats").Get<ConsumableResource>(_resource);
        }
    }
}
