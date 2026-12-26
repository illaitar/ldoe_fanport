// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FurnitureWorkbenchRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FurnitureWorkbenchRequirement : Requirement
    {
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4760c24
        public FurnitureWorkbenchRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _requirement = BuildTyped<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x4760ddc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return _requirement.Check(entity.Get<IWorkbench>("workbench"), arguments);
        }
    }
}
