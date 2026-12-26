// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalBossAccessUnlockedByLocationRequirementObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalBossAccessUnlockedByLocationRequirementObserver : RequirementObserver<RegionalBossAccessUnlockedByLocationRequirement>
    {
        private readonly RegionalEncountersModelProvider _regionalEncountersModelProvider;

        // PORTED_RVA: 0x5dfd8d0
        public RegionalBossAccessUnlockedByLocationRequirementObserver(IEntity entity, RegionalBossAccessUnlockedByLocationRequirement requirement)
            : base(entity, requirement)
        {
            _regionalEncountersModelProvider = _entity.Context.Player.RegionalEncountersModelProvider;
        }

        // PORTED_RVA: 0x5dfd9c8
        protected override void OnAttach()
        {
            _regionalEncountersModelProvider.AvailableModelAdded += OnAvailableModelChanged;
            _regionalEncountersModelProvider.AvailableModelRemoved += OnAvailableModelChanged;
            _regionalEncountersModelProvider.ActiveEncounterCompleted += OnActiveEncounterCompleted;
        }

        // PORTED_RVA: 0x5dfdcec
        private void OnAvailableModelChanged(RegionalEncountersModel _)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x5dfdd34
        private void OnActiveEncounterCompleted(EncountersStageDescription _1, ValueTuple<string, string, int, double> _2)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x5dfdd7c
        protected override void OnDetach()
        {
            _regionalEncountersModelProvider.AvailableModelAdded -= OnAvailableModelChanged;
            _regionalEncountersModelProvider.AvailableModelRemoved -= OnAvailableModelChanged;
            _regionalEncountersModelProvider.ActiveEncounterCompleted -= OnActiveEncounterCompleted;
        }
    }
}
