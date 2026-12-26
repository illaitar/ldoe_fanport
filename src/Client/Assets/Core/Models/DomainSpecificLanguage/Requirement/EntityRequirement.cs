// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EntityRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EntityRequirement : Requirement, IWrappedRequirement, IRequirement, ITyped
    {
        private readonly IRequirement _requirement;
        private readonly string _entityId;

        // PORTED_RVA: 0x475bacc
        public EntityRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            _entityId = descrNode.GetString("entity_id", "");
        }

        // PORTED_RVA: 0x475bbe0
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(GetEntity(entity, arguments), arguments);
        }

        // PORTED_RVA: 0x475bd48
        public IRequirement GetWrappedRequirement(IArguments arguments = null)
        {
            return _requirement;
        }

        // PORTED_RVA: 0x475bc9c
        public IEntity GetEntity(IEntity entity, IArguments arguments = null)
        {
            return arguments.GetEntity(_entityId);
        }
    }
}
