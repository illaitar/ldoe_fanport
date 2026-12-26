// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ResearchRequirementObserver
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Research;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ResearchRequirementObserver : RequirementObserver<ResearchRequirement>
    {
        private IRequirementObserver _researchObserver;

        // PORTED_RVA: 0x47bfb6c
        public ResearchRequirementObserver(IEntity entity, ResearchRequirement requirement)
            : base(entity.Context.Player, requirement)
        {
        }

        // PORTED_RVA: 0x47bfc4c
        protected override void OnAttach()
        {
            IResearch research = _requirement.GetResearch(_entity);
            _researchObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                research.Description.Requirement.Type,
                _entity,
                research.Description.Requirement);
            _researchObserver.Completed += OnCompleted;
            _researchObserver.Incompleted += OnIncompleted;
        }

        // PORTED_RVA: 0x47c012c
        private void OnCompleted(IRequirementObserver observer)
        {
            CallCompleted();
        }

        // PORTED_RVA: 0x47c0174
        private void OnIncompleted(IRequirementObserver observer)
        {
            CallIncompleted();
        }

        // PORTED_RVA: 0x47c01bc
        protected override void OnDetach()
        {
            if (_researchObserver != null)
            {
                _researchObserver.Completed -= OnCompleted;
                _researchObserver.Incompleted -= OnIncompleted;
            }
        }
    }
}
