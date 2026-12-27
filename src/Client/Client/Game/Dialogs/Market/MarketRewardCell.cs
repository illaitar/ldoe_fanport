// PORTED_CLASS: Client.Game.Dialogs.Market.MarketRewardCell
using System;
using System.Globalization;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Client.Game.Dialogs.Market
{
    public sealed class MarketRewardCell : RewardCell, IPointerClickHandler, IEventSystemHandler
    {
        public enum State
        {
            Locked = 0,
            Available = 1,
            Sold = 2,
        }

        public readonly struct Data
        {
            public readonly (string, int) PoolPosition;
            public readonly double Price;
            public readonly bool ShowCountGradient;

            // PORTED_RVA: 0x512d750
            public Data((string, int) poolPosition, double price, bool showCountGradient = false)
            {
                PoolPosition = poolPosition;
                Price = price;
                ShowCountGradient = showCountGradient;
            }
        }

        [SerializeField]
        private StateGroup _stateGroup;
        [SerializeField]
        private CustomText _costLabel;
        [SerializeField]
        private GameObject _selection;
        private State _state;

        // PORTED_RVA: 0x512dac8
        // PORTED_RVA: 0x512e06c
        public event Action<MarketRewardCell> Clicked = delegate { };

        // PORTED_RVA: 0x51309f0
        // PORTED_RVA: 0x5130a00
        public Data UserData { get; private set; }

        // PORTED_RVA: 0x5130a20
        // PORTED_RVA: 0x5130a28
        public int OrdinalIndex { get; private set; }

        // PORTED_RVA: 0x512d9d0
        public bool IsSelectable => _state == State.Available;

        // PORTED_RVA: 0x5130a30
        public SingleRewardInfo RewardInfo => _info;

        // PORTED_RVA: 0x5130a38
        protected override bool ShowCountGradient => UserData.ShowCountGradient;

        // PORTED_RVA: 0x5130a44
        protected override void OnInit()
        {
            SetState(State.Locked);
        }

        // PORTED_RVA: 0x512d78c
        public void SetUserData(Data userData)
        {
            UserData = userData;
            _costLabel.text = userData.Price.ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x512d830
        public void SetOrdinalIndex(int ordinalIndex)
        {
            OrdinalIndex = ordinalIndex;
        }

        // PORTED_RVA: 0x512d838
        public void SetState(State state)
        {
            _stateGroup.State = (int)state;
            _state = state;
        }

        // PORTED_RVA: 0x512ee3c
        public void Select(bool isSelected)
        {
            _selection.SetActive(isSelected);
        }

        // PORTED_RVA: 0x5130a74
        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            Clicked.Invoke(this);
        }

        // PORTED_RVA: 0x5130a98
        public MarketRewardCell()
        {
        }
    }
}
