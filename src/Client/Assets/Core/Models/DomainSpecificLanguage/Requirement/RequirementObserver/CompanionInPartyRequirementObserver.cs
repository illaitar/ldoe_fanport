// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.CompanionInPartyRequirementObserver
using Assets.Core.Models.Companions;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class CompanionInPartyRequirementObserver : RequirementObserver<CompanionInPartyRequirement>
    {
        private readonly CompanionService _companions;

        // PORTED_RVA: 0x4783848
        public CompanionInPartyRequirementObserver(IEntity entity, CompanionInPartyRequirement requirement) : base(entity, requirement)
        {
            _companions = _entity.Context.Player.Companions;
        }

        // PORTED_RVA: 0x4783940
        protected override void OnAttach()
        {
            _companions.Changed += OnCompanionChanged;
        }

        // PORTED_RVA: 0x47839d0
        protected override void OnDetach()
        {
            _companions.Changed -= OnCompanionChanged;
        }

        // PORTED_RVA: 0x4783a60
        private void OnCompanionChanged(string companionId)
        {
            UpdateCompletedState();
        }
    }
}
