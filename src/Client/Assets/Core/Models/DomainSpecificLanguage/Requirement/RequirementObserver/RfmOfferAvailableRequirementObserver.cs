// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.RfmOfferAvailableRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.Rfm;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public class RfmOfferAvailableRequirementObserver : RequirementObserver<RfmOfferAvailableRequirement>
    {
        private RfmOfferModel _model;

        // PORTED_RVA: 0x47c11ec
        public RfmOfferAvailableRequirementObserver(IEntity entity, RfmOfferAvailableRequirement requirement)
            : base(entity, requirement)
        {
        }

        // PORTED_RVA: 0x47c124c
        protected override void OnAttach()
        {
            _model = _entity.Get<RfmOfferModel>("rfm_offer");
            _model.Changed += OnChanged;
        }

        // PORTED_RVA: 0x47c13a0
        private void OnChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47c13e8
        protected override void OnDetach()
        {
            if (_model != null)
            {
                _model.Changed -= OnChanged;
            }
        }
    }
}
