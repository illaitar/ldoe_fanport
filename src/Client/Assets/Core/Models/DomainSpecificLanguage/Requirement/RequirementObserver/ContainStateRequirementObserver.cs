// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ContainStateRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.States;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class ContainStateRequirementObserver : RequirementObserver<ContainStateRequirement>
    {
        private IStates _states;

        // PORTED_RVA: 0x478ad3c
        public ContainStateRequirementObserver(IEntity entity, ContainStateRequirement requirement) : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x478ad9c
        protected override void OnAttach()
        {
            _states = _entity.Get<IStates>("states");
            _states.Changed += OnStatesChanged;
        }

        // PORTED_RVA: 0x478af50
        protected override void OnDetach()
        {
            _states.Changed -= OnStatesChanged;
        }

        // PORTED_RVA: 0x478b044
        private void OnStatesChanged(IStates states)
        {
            UpdateCompletedState();
        }
    }
}
