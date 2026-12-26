// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.EntityLocationRequirementObserver
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class EntityLocationRequirementObserver : WrappedRequirementObserver
    {
        // PORTED_RVA: 0x478e4f8
        public EntityLocationRequirementObserver(IEntity entity, IWrappedRequirement requirement)
            : base(entity.Context.Location, requirement)
        {
        }
    }
}
