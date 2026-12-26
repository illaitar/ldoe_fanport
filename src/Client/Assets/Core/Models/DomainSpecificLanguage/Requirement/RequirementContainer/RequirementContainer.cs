// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer.RequirementContainer
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer
{
    public class RequirementContainer : Description.Description, IRequirementContainer, IDescription, IIdentified
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4781210
        public IRequirement Requirement => _requirement;

        // PORTED_RVA: 0x4781194
        public RequirementContainer(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _requirement = BuildTypedDescription<IRequirement>(descrNode);
        }
    }
}
