// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.EntityIdRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class EntityIdRequirement : Requirement
    {
        private readonly string _id;

        // PORTED_RVA: 0x475b2d8
        public EntityIdRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x475b38c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Id == _id;
        }
    }
}
