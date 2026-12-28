// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxNameSearchFilter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Shop.Controllers.InboxItems.DataProvider;
using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Game.Shop.Controllers
{
    internal sealed class InboxNameSearchFilter : IInboxFilter
    {
        private readonly GameManager _manager;
        private readonly List<IInboxItemControllerDataProvider> _matchedItems = new List<IInboxItemControllerDataProvider>();
        private string _searchText = string.Empty;

        // PORTED_RVA: 0x4927e70
        public bool HasSearchText => !string.IsNullOrEmpty(_searchText);

        // PORTED_RVA: 0x492b4dc
        public string SearchText => _searchText;

        // PORTED_RVA: 0x4928628
        public InboxNameSearchFilter(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4929b88
        public void SetSearchText(string text)
        {
            _searchText = text?.Trim() ?? string.Empty;
        }

        // PORTED_RVA: 0x4929428
        public void Filter(ICollection<IInboxItemControllerDataProvider> collection, string tabTag)
        {
            if (string.IsNullOrEmpty(_searchText))
            {
                return;
            }

            CompareInfo compareInfo = LocalizationManager.CurrentCulture?.CompareInfo;
            _matchedItems.Clear();
            foreach (IInboxItemControllerDataProvider item in collection)
            {
                string name = InboxItemNameResolver.GetLocalizedName(_manager, item);
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }

                int index = compareInfo == null
                    ? name.IndexOf(_searchText, StringComparison.OrdinalIgnoreCase)
                    : compareInfo.IndexOf(name, _searchText, CompareOptions.IgnoreCase);
                if (index >= 0)
                {
                    _matchedItems.Add(item);
                }
            }

            collection.Clear();
            foreach (IInboxItemControllerDataProvider item in _matchedItems)
            {
                collection.Add(item);
            }
        }
    }
}
