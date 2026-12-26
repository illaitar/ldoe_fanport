// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.IsAnyRfmOfferAvailableRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Rfm;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class IsAnyRfmOfferAvailableRequirementObserver : RequirementObserver<IsAnyRfmOfferAvailableRequirement>
    {
        private RfmOfferModel _model;

        // PORTED_RVA: 0x47b3704
        public IsAnyRfmOfferAvailableRequirementObserver(IEntity entity, IsAnyRfmOfferAvailableRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47b3764
        protected override void OnAttach()
        {
            _model = _entity.Get<RfmOfferModel>("rfm_offer");
            _model.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47b38b8
        private void OnChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b3900
        protected override void OnDetach()
        {
            if (_model != null)
            {
                _model.Changed -= OnChanged;
            }
        }
    }
}
