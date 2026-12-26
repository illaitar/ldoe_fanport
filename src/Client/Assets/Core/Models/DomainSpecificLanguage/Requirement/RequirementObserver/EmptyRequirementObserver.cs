// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EmptyRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EmptyRequirementObserver : RequirementObserver<IRequirement>
    {
        // PORTED_RVA: 0x478d868
        public EmptyRequirementObserver(IEntity entity, IRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478d8c8
        protected override void OnAttach()
        {
        }

        // PORTED_RVA: 0x478d8cc
        protected override void OnDetach()
        {
        }
    }
}
