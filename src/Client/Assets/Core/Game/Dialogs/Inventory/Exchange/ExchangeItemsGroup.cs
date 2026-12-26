// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.ExchangeItemsGroup
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public class ExchangeItemsGroup : MonoBehaviour
    {
        [SerializeField]
        private CustomText _text;
        [SerializeField]
        private StateElementBase _colorState;

        // PORTED_RVA: 0x50d2dac
        // PORTED_RVA: 0x50d2db4
        [field: SerializeField]
        public Transform RootForCells { get; private set; }

        // PORTED_RVA: 0x50d2dbc
        public void SetText(string text)
        {
            _text.text = text;
        }

        // PORTED_RVA: 0x50d2dd4
        public void SetTextState(ExchangeItemColorState state)
        {
            if (_colorState != null)
            {
                _colorState.State = (int)state;
            }
        }

        // PORTED_RVA: 0x50d2e70
        public ExchangeItemsGroup()
        {
        }
    }
}
