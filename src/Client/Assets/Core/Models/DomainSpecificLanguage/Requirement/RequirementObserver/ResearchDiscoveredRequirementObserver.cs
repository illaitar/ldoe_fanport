// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ResearchDiscoveredRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Research;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ResearchDiscoveredRequirementObserver : RequirementObserver<ResearchDiscoveredRequirement>
    {
        private IResearch _research;

        // PORTED_RVA: 0x47bf838
        public ResearchDiscoveredRequirementObserver(IEntity entity, ResearchDiscoveredRequirement requirement)
            : base(entity.Context.Player, requirement)
        {
        }

        // PORTED_RVA: 0x47bf918
        protected override void OnAttach()
        {
            _research = _requirement.GetResearch(_entity);
            _research.OnDiscover += OnDiscovered;
        }

        // PORTED_RVA: 0x47bfa30
        private void OnDiscovered(IResearch research)
        {
            CallCompleted();
        }

        // PORTED_RVA: 0x47bfa78
        protected override void OnDetach()
        {
            _research.OnDiscover -= OnDiscovered;
        }
    }
}
