// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalBossAccessUnlockedByModelRequirementObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalBossAccessUnlockedByModelRequirementObserver : RequirementObserver<RegionalBossAccessUnlockedByModelRequirement>
    {
        private readonly RegionalEncountersModel _regionalEncountersModel;

        // PORTED_RVA: 0x5dfe264
        public RegionalBossAccessUnlockedByModelRequirementObserver(IEntity entity, RegionalBossAccessUnlockedByModelRequirement requirement)
            : base(entity, requirement)
        {
            _regionalEncountersModel = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(requirement.Model);
        }

        // PORTED_RVA: 0x5dfe384
        protected override void OnAttach()
        {
            _regionalEncountersModel.AvailableCompleted += OnAvailableChanged;
            _regionalEncountersModel.AvailableIncompleted += OnAvailableChanged;
            _regionalEncountersModel.ActiveEncounterCompleted += OnActiveEncounterCompleted;
        }

        // PORTED_RVA: 0x5dfe618
        private void OnAvailableChanged(RegionalEncountersModel _)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x5dfe660
        private void OnActiveEncounterCompleted(EncountersStageDescription _1, ValueTuple<string, string, int, double> _2)
        {
            UpdateCompletedState();
        }

        // PORTED_RVA: 0x5dfe6a8
        protected override void OnDetach()
        {
            _regionalEncountersModel.AvailableCompleted -= OnAvailableChanged;
            _regionalEncountersModel.AvailableIncompleted -= OnAvailableChanged;
            _regionalEncountersModel.ActiveEncounterCompleted -= OnActiveEncounterCompleted;
        }
    }
}
