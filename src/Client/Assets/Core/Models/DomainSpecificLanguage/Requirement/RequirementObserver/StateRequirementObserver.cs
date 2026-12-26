// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.StateRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.State;
using Assets.Core.Models.States;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class StateRequirementObserver : RequirementObserver<StateRequirement>
    {
        private readonly IState _state;

        // PORTED_RVA: 0x47c2328
        public StateRequirementObserver(IEntity entity, StateRequirement requirement)
            : base(entity, requirement)
        {
            _state = _entity.Get<IStates>("states")[_requirement.State];
        }

        // PORTED_RVA: 0x47c24cc
        protected override void OnAttach()
        {
            _state.Changed += OnStatesChanged;
        }

        // PORTED_RVA: 0x47c25bc
        private void OnStatesChanged(IState state)
        {
            if (_requirement.Check(_entity, _entity.Context.Arguments))
            {
                CallCompleted();
            }
            else
            {
                CallIncompleted();
            }
        }

        // PORTED_RVA: 0x47c26d0
        protected override void OnDetach()
        {
            _state.Changed -= OnStatesChanged;
        }
    }
}
