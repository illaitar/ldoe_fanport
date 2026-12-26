// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.ZombieHunting.ZombieHuntingRewardsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.ResourceView;
using UnityEngine;
using UnityEngine.UI;

namespace Client.Game.Dialogs.OverlayDialogs.ZombieHunting
{
    public class ZombieHuntingRewardsContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x5123b10
        // PORTED_RVA: 0x5123b18
        [field: SerializeField]
        public ResourceView FirstCurrencyView { get; private set; }

        // PORTED_RVA: 0x5123b20
        // PORTED_RVA: 0x5123b28
        [field: SerializeField]
        public Button BuyFirstCurrencyButton { get; private set; }

        // PORTED_RVA: 0x5123b30
        // PORTED_RVA: 0x5123b38
        [field: SerializeField]
        public ResourceView SecondCurrencyView { get; private set; }

        // PORTED_RVA: 0x5123b40
        // PORTED_RVA: 0x5123b48
        [field: SerializeField]
        public Button BuySecondCurrencyButton { get; private set; }

        // PORTED_RVA: 0x5123b50
        // PORTED_RVA: 0x5123b58
        [field: SerializeField]
        public List<ZombieHuntingCardContainer> Cards { get; private set; }

        // PORTED_RVA: 0x5123b60
        // PORTED_RVA: 0x5123b68
        [field: SerializeField]
        public Button BuyPremiumButton { get; private set; }

        // PORTED_RVA: 0x5123b70
        // PORTED_RVA: 0x5123b78
        [field: SerializeField]
        public StateElementBase BuyPremiumState { get; private set; }

        // PORTED_RVA: 0x5123b80
        // PORTED_RVA: 0x5123b88
        [field: SerializeField]
        public Transform RewardsRoot { get; private set; }

        // PORTED_RVA: 0x5123b90
        public ZombieHuntingRewardsContainer()
        {
        }
    }
}
