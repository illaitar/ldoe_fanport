// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver.HasRegionalActiveEncountersRequirementObserver
using Assets.Core.Models.Entity;
using Assets.Core.Models.RegionalEncounters;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver
{
    public sealed class HasRegionalActiveEncountersRequirementObserver : RequirementObserver<HasRegionalActiveEncountersRequirement>
    {
        private readonly RegionalEncountersModel _regionalEncountersModel;

        // PORTED_RVA: 0x47b04fc
        public HasRegionalActiveEncountersRequirementObserver(IEntity entity, HasRegionalActiveEncountersRequirement requirement)
            : base(entity, requirement)
        {
            _regionalEncountersModel = _entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(_requirement.Model);
        }

        // PORTED_RVA: 0x47b0624
        protected override void OnAttach()
        {
            _regionalEncountersModel.Changed += OnChanged;
            _regionalEncountersModel.AvailableCompleted += OnAvailableChanged;
            _regionalEncountersModel.AvailableIncompleted += OnAvailableChanged;
        }

        // PORTED_RVA: 0x47b0744
        private void OnChanged()
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b078c
        private void OnAvailableChanged(RegionalEncountersModel _)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x47b07d4
        protected override void OnDetach()
        {
            _regionalEncountersModel.Changed -= OnChanged;
            _regionalEncountersModel.AvailableCompleted -= OnAvailableChanged;
            _regionalEncountersModel.AvailableIncompleted -= OnAvailableChanged;
        }
    }
}
