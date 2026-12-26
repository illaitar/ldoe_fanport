// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.ReputationPremiumRequirementObserver
using Assets.Core.Game.Dialogs.OverlayDialogs.Reputation;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class ReputationPremiumRequirementObserver : RequirementObserver<ReputationPremiumRequirement>
    {
        private readonly ReputationModel _reputation;

        // PORTED_RVA: 0x47bf540
        public ReputationPremiumRequirementObserver(IEntity entity, ReputationPremiumRequirement requirement)
            : base(entity, requirement)
        {
            _reputation = _entity.Context.Player.EventModelStorage.GetModel<ReputationModel>(_requirement.ReputationId);
        }

        // PORTED_RVA: 0x47bf668
        protected override void OnAttach()
        {
            _reputation.PremiumUnlocked += OnChanged;
            _reputation.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47bf72c
        protected override void OnDetach()
        {
            _reputation.PremiumUnlocked -= OnChanged;
            _reputation.Changed -= OnChanged;
        }

        // PORTED_RVA: 0x47bf7f0
        private void OnChanged()
        {
            UpdateCompletedState();
        }
    }
}
