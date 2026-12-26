// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalTotalCountAmountObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalTotalCountAmountObserver : AmountObserver<RegionalTotalCountAmount>
    {
        private readonly RegionalEncountersModelProvider _provider;

        // PORTED_RVA: 0x5e194cc
        public RegionalTotalCountAmountObserver(IEntity entity, RegionalTotalCountAmount amount)
            : base(entity, amount)
        {
            _provider = entity.Context.Player.RegionalEncountersModelProvider;
        }

        // PORTED_RVA: 0x5e195c0
        public override void Attach()
        {
            _provider.AvailableModelAdded += OnAvailableModelChanged;
            _provider.AvailableModelRemoved += OnAvailableModelChanged;
            _provider.ActiveEncounterCompleted += OnActiveEncounterCompleted;
        }

        // PORTED_RVA: 0x5e196e0
        private void OnAvailableModelChanged(RegionalEncountersModel _)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e19728
        private void OnActiveEncounterCompleted(EncountersStageDescription _1, ValueTuple<string, string, int, double> _2)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e19770
        public override void Detach()
        {
            _provider.AvailableModelAdded -= OnAvailableModelChanged;
            _provider.AvailableModelRemoved -= OnAvailableModelChanged;
            _provider.ActiveEncounterCompleted -= OnActiveEncounterCompleted;
        }
    }
}
