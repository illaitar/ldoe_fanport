// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IsSyncRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class IsSyncRequirementObserver : RequirementObserver<IsSyncRequirement>
    {
        private IState _state;

        // PORTED_RVA: 0x47b3bec
        public IsSyncRequirementObserver(IEntity entity, IsSyncRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b3c4c
        protected override void OnAttach()
        {
            _state = ((Player)_entity).Character.States["is_sync"];
            _state.Changed += OnStateChanged;
        }

        // PORTED_RVA: 0x47b3e38
        protected override void OnDetach()
        {
            _state.Changed -= OnStateChanged;
        }

        // PORTED_RVA: 0x47b3f2c
        private void OnStateChanged(IState state)
        {
            UpdateCompletedState();
        }
    }
}
