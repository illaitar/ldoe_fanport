// PORTED_CLASS: Assets.Core.Game.Battle.CurrenciesUiContainer
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public sealed class CurrenciesUiContainer : MonoBehaviour
    {
        [SerializeField]
        private List<CurrencyUiItem> _items;

        // PORTED_RVA: 0x4a33cdc
        public IList<CurrencyUiItem> Items => _items;

        // PORTED_RVA: 0x4a33ce4
        public CurrenciesUiContainer()
        {
        }
    }
}
