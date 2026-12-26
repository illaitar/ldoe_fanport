// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncounterOnCurrentLocationRequirementObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncounterOnCurrentLocationRequirementObserver : RequirementObserver<RegionalEncounterOnCurrentLocationRequirement>
    {
        private readonly RegionalEncountersModelProvider _regionalEncountersModelProvider;

        // PORTED_RVA: 0x5dfeb04
        public RegionalEncounterOnCurrentLocationRequirementObserver(IEntity entity, RegionalEncounterOnCurrentLocationRequirement requirement)
            : base(entity, requirement)
        {
            _regionalEncountersModelProvider = _entity.Context.Player.RegionalEncountersModelProvider;
        }

        // PORTED_RVA: 0x5dfebfc
        protected override void OnAttach()
        {
            _entity.Context.Player.GlobalMapMovement.Changed += OnStateChanged;
            _regionalEncountersModelProvider.Changed += OnStateChanged;
        }

        // PORTED_RVA: 0x5dfeddc
        protected override void OnDetach()
        {
            _entity.Context.Player.GlobalMapMovement.Changed -= OnStateChanged;
            _regionalEncountersModelProvider.Changed -= OnStateChanged;
        }

        // PORTED_RVA: 0x5dfefbc
        private void OnStateChanged()
        {
            UpdateCompletedState();
        }
    }
}
