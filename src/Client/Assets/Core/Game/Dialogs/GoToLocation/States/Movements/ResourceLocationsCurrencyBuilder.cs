// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.States.Movements.ResourceLocationsCurrencyBuilder
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Models.Location;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Dialogs.GoToLocation.States.Movements
{
    public sealed class ResourceLocationsCurrencyBuilder : ILocationsCurrencyBuilder
    {
        private readonly Player _player;
        private Dictionary<string, double> _resourceCurrencies;
        private readonly IAwaiter<bool> _completedAwaiter = CompletedAwaiter.Of(true);

        // PORTED_RVA: 0x5013b2c
        public ResourceLocationsCurrencyBuilder(Player player)
        {
            _player = player;
        }

        // PORTED_RVA: 0x501773c
        public IAwaiter<bool> CheckCurrencyLimitAsync(string locationId)
        {
            return _completedAwaiter;
        }

        // PORTED_RVA: 0x5017744
        public void Build(string locationId)
        {
            _resourceCurrencies ??= new Dictionary<string, double>();
            _resourceCurrencies.Clear();
            if (!_player.References.AutopassingLocationViews.TryGetValue(locationId, out AutoPassingLocationViewDescription viewDescription))
            {
                return;
            }
            foreach (KeyValuePair<string, string> pair in viewDescription.ResourcesToApply)
            {
                if (_player.Resources.ContainsKey(pair.Value))
                {
                    _resourceCurrencies.Add(pair.Value, _player.Resources[pair.Value].GetAmount());
                }
            }
        }

        // PORTED_RVA: 0x5017c9c
        public Dictionary<string, double> GetDiff()
        {
            return _resourceCurrencies.ToDictionary(
                pair => pair.Key,
                pair => _player.Resources[pair.Key].GetAmount() - pair.Value);
        }

        // PORTED_RVA: 0x5017df0
        public bool TryGetCurrencyIcon(string currencyId, out string icon)
        {
            icon = null;
            if (_player.References.ResourceViewDescriptions.TryGetValue(currencyId, out ResourceViewDescription viewDescription))
            {
                icon = viewDescription.Icon;
            }
            return icon != null;
        }
    }
}
