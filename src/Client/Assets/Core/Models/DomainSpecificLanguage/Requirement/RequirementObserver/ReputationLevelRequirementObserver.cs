// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ReputationLevelRequirementObserver
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ReputationLevelRequirementObserver : RequirementObserver<ReputationLevelRequirement>
    {
        private readonly ReputationModel _reputation;

        // PORTED_RVA: 0x47bf0dc
        public ReputationLevelRequirementObserver(IEntity entity, ReputationLevelRequirement requirement)
            : base(entity, requirement)
        {
            _reputation = _entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(_requirement.ReputationId);
        }

        // PORTED_RVA: 0x47bf204
        protected override void OnAttach()
        {
            _reputation.Changed += OnChanged;
            _reputation.ReputationLevelResource.LevelChanged += OnLevelChanged;
        }

        // PORTED_RVA: 0x47bf358
        protected override void OnDetach()
        {
            _reputation.Changed -= OnChanged;
            _reputation.ReputationLevelResource.LevelChanged -= OnLevelChanged;
        }

        // PORTED_RVA: 0x47bf4b0
        private void OnChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47bf4f8
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateCompletedState();
        }
    }
}
