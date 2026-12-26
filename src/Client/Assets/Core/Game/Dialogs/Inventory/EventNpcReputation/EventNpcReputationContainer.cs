// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcReputationContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcReputationContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        [Space]
        public Image Image;
        public CustomText Message;
        [Space]
        public EventNpcExchangeController EventNpcExchange;
        [Space]
        public CustomText Timer;

        // PORTED_RVA: 0x50dde00
        public EventNpcReputationContainer()
        {
        }
    }
}
