// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalTotalCountByModelAmountObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public class RegionalTotalCountByModelAmountObserver : AmountObserver<RegionalTotalCountByModelAmount>
    {
        private readonly RegionalEncountersModel _model;

        // PORTED_RVA: 0x5e19b30
        public RegionalTotalCountByModelAmountObserver(IEntity entity, RegionalTotalCountByModelAmount amount)
            : base(entity, amount)
        {
            _model = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(amount.Model);
        }

        // PORTED_RVA: 0x5e19c50
        public override void Attach()
        {
            _model.Changed += OnModelChanged;
            _model.ActiveEncounterCompleted += OnActiveEncounterCompleted;
        }

        // PORTED_RVA: 0x5e19d3c
        private void OnActiveEncounterCompleted(EncountersStageDescription _1, ValueTuple<string, string, int, double> _2)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e19d84
        private void OnModelChanged()
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e19dcc
        public override void Detach()
        {
            _model.Changed -= OnModelChanged;
            _model.ActiveEncounterCompleted -= OnActiveEncounterCompleted;
        }
    }
}
