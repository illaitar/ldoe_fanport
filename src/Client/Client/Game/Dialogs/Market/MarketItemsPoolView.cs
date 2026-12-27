// PORTED_CLASS: Client.Game.Dialogs.Market.MarketItemsPoolView
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Client.Game.Dialogs.Market
{
    public sealed class MarketItemsPoolView : MonoBehaviour
    {
        [SerializeField]
        private StateGroup _state;
        [SerializeField]
        private CustomText _levelLabel;
        [SerializeField]
        private MarketRewardCell[] _items;

        // PORTED_RVA: 0x51309e0
        public MarketRewardCell[] Items => _items;

        // PORTED_RVA: 0x512c93c
        public void SetAvailable(bool isAvailable)
        {
            _state.State = isAvailable ? 0 : 1;
            foreach (MarketRewardCell item in _items)
            {
                item.SetState(isAvailable ? MarketRewardCell.State.Available : MarketRewardCell.State.Locked);
            }
        }

        // PORTED_RVA: 0x512c9e0
        public void SetLevel(int level, string labelText)
        {
            if (level != 0)
            {
                labelText = string.Format("{0} {1}", level, labelText);
            }

            _levelLabel.text = labelText;
        }

        // PORTED_RVA: 0x51309e8
        public MarketItemsPoolView()
        {
        }
    }
}
