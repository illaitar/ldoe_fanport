// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalVisitedLocationsCountAmountObserver
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalVisitedLocationsCountAmountObserver : AmountObserver<RegionalVisitedLocationsCountAmount>
    {
        private readonly RegionalEncountersModel _model;

        // PORTED_RVA: 0x5e1a1a4
        public RegionalVisitedLocationsCountAmountObserver(IEntity entity, RegionalVisitedLocationsCountAmount amount)
            : base(entity, amount)
        {
            _model = entity.Context.Player.EventModelStorage.GetModel<RegionalEncountersModel>(amount.Model);
        }

        // PORTED_RVA: 0x5e1a2c4
        public override void Attach()
        {
            _model.Changed += OnModelChanged;
        }

        // PORTED_RVA: 0x5e1a354
        private void OnModelChanged()
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5e1a39c
        public override void Detach()
        {
            _model.Changed -= OnModelChanged;
        }
    }
}
