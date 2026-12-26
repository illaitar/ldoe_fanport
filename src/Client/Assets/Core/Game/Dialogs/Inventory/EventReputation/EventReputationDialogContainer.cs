// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventReputation.EventReputationDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Exchange;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.EventReputation
{
    public class EventReputationDialogContainer : MonoBehaviour
    {
        public GameObject Root;

        // PORTED_RVA: 0x50d6e3c
        // PORTED_RVA: 0x50d6e44
        [field: SerializeField]
        public ExchangeBubble ExchangeBubble { get; private set; }

        // PORTED_RVA: 0x50d6e4c
        // PORTED_RVA: 0x50d6e54
        [field: SerializeField]
        public AnimatedExperienceBarController AnimatedExperienceBar { get; private set; }

        // PORTED_RVA: 0x50d6e5c
        // PORTED_RVA: 0x50d6e64
        [field: SerializeField]
        public EventReputationExchangeContainer EventReputationExchangeContainer { get; private set; }

        // PORTED_RVA: 0x50d6e6c
        public EventReputationDialogContainer()
        {
        }
    }
}
