// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncountersAutoPassingViewModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncountersAutoPassingViewModel : AutoPassingViewModel
    {
        private readonly Player _player;
        private readonly string _locationId;
        private readonly RegionalEncounterLocationsCurrencyBuilder _locationsCurrencyBuilder;

        // PORTED_RVA: 0x5e1adb8
        public RegionalEncountersAutoPassingViewModel(Player player, string locationId)
            : base(player, locationId)
        {
            _player = player;
            _locationId = locationId;
            _locationsCurrencyBuilder = new RegionalEncounterLocationsCurrencyBuilder(player);
        }

        // PORTED_RVA: 0x5e1ae6c
        public override void OnAutoPassCompleted(bool success)
        {
            if (success)
            {
                TryCompleteEncounterByLocation();
            }
        }

        // PORTED_RVA: 0x5e1aed8
        protected override void OnAutoPassByAdsCompleted(bool success)
        {
            if (success)
            {
                TryCompleteEncounterByLocation();
            }
        }

        // PORTED_RVA: 0x5e1aee4
        public override IAwaiter<bool> CheckCurrencyLimit(string locationId)
        {
            return _locationsCurrencyBuilder.CheckCurrencyLimitAsync(locationId);
        }

        // PORTED_RVA: 0x5e1aef8
        public override void BuildLocationsCurrency(string locationId)
        {
            base.BuildLocationsCurrency(locationId);
            _locationsCurrencyBuilder.Build(locationId);
        }

        // PORTED_RVA: 0x5e1af2c
        public override Dictionary<string, double> GetDiffLocationsCurrency()
        {
            Dictionary<string, double> diff = base.GetDiffLocationsCurrency();
            diff.Add(_locationsCurrencyBuilder.GetDiff());
            return diff;
        }

        // PORTED_RVA: 0x5e1af98
        public override bool TryGetIconByCurrency(string currencyId, out string icon)
        {
            if (base.TryGetIconByCurrency(currencyId, out icon))
            {
                return true;
            }

            return _locationsCurrencyBuilder.TryGetCurrencyIcon(currencyId, out icon);
        }

        // PORTED_RVA: 0x5e1ae78
        private void TryCompleteEncounterByLocation()
        {
            if (_player.RegionalEncountersModelProvider.TryGetAvailableModelByLocation(_locationId, RegionalEncountersModelProvider.Filter.OnlyActive, out RegionalEncountersModel model, out string _))
            {
                model.TryAutoPassEncounterByLocation(_locationId);
            }
        }
    }
}
