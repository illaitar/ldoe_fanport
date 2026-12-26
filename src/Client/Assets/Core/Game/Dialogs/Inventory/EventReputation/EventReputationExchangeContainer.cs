// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventReputation.EventReputationExchangeContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Exchange;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EventReputation
{
    public class EventReputationExchangeContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x50d6e74
        // PORTED_RVA: 0x50d6e7c
        [field: SerializeField]
        public CustomText Timer { get; private set; }

        // PORTED_RVA: 0x50d6e84
        // PORTED_RVA: 0x50d6e8c
        [field: SerializeField]
        public ExchangePanelController ExchangePanelController { get; private set; }

        // PORTED_RVA: 0x50d6e94
        // PORTED_RVA: 0x50d6e9c
        [field: SerializeField]
        public Button AutofillButton { get; private set; }

        // PORTED_RVA: 0x50d6ea4
        public EventReputationExchangeContainer()
        {
        }
    }
}
