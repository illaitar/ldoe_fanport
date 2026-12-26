// PORTED_CLASS: Assets.Core.Models.RegionalEncounters.RegionalEncounterLocationsCurrencyBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.GoToLocation.States.Movements;
using Assets.Core.Game.Dialogs.OverlayDialogs.CurrencyLimitWarningDialog;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.RegionalEncounters
{
    public sealed class RegionalEncounterLocationsCurrencyBuilder : ILocationsCurrencyBuilder
    {
        private readonly Player _player;
        private Dictionary<string, double> _regionalCurrencies;
        private const string BossPoints = "boss_points";
        private const string AdditionalResourceAmount = "additional_resource_amount";

        // PORTED_RVA: 0x5e1a42c
        public RegionalEncounterLocationsCurrencyBuilder(Player player)
        {
            _player = player;
        }

        // PORTED_RVA: 0x5e1a45c
        // PORTED_RVA: 0x5e1a998
        // PORTED_RVA: 0x5e1ad60
        public async IAwaiter<bool> CheckCurrencyLimitAsync(string locationId)
        {
            if (!_player.RegionalEncountersModelProvider.TryGetAvailableModelByLocation(locationId, RegionalEncountersModelProvider.Filter.OnlyActive, out RegionalEncountersModel model, out string questId))
            {
                return true;
            }

            return await model.CheckAdditionalResourceLimitAsync(questId);
        }

        // PORTED_RVA: 0x5e1a544
        public void Build(string locationId)
        {
            _regionalCurrencies ??= new Dictionary<string, double>();
            _regionalCurrencies.Clear();

            if (!_player.RegionalEncountersModelProvider.TryGetAvailableModelByLocation(locationId, RegionalEncountersModelProvider.Filter.OnlyActive, out RegionalEncountersModel model, out string questId))
            {
                return;
            }

            ValueTuple<int, double> points = model.GetRealAwardedEncounterPoints(questId);
            if (points.Item1 > 0)
            {
                _regionalCurrencies.Add($"{model.Id}/{BossPoints}", points.Item1);
            }

            if (points.Item2 > 0.0 && model.Description.TryGetAdditionalResource(_player.Context, out IResource resource))
            {
                double overflow = CurrencyLimitChecker.GetOverflowAmount(resource, resource.GetAmount() + points.Item2);
                _regionalCurrencies.Add($"{model.Id}/{AdditionalResourceAmount}", points.Item2 - overflow);
            }
        }

        // PORTED_RVA: 0x5e1a7d4
        public Dictionary<string, double> GetDiff()
        {
            return _regionalCurrencies;
        }

        // PORTED_RVA: 0x5e1a7dc
        public bool TryGetCurrencyIcon(string currencyId, out string icon)
        {
            icon = null;
            if (currencyId.Contains(BossPoints))
            {
                icon = GetModelByCurrency(currencyId).Description.EncountersStage.BossPointsSmallIcon;
            }
            else if (currencyId.Contains(AdditionalResourceAmount))
            {
                GetModelByCurrency(currencyId).Description.TryGetAdditionalResourceView(out ResourceViewDescription resourceView);
                icon = resourceView.Icon;
            }

            return icon != null;
        }

        // PORTED_RVA: 0x5e1a8f8
        private RegionalEncountersModel GetModelByCurrency(string currencyId)
        {
            string modelId = currencyId.Split('/')[0];
            return _player.EventModelStorage.GetModel<RegionalEncountersModel>(modelId);
        }
    }
}
