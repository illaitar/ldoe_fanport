// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.ConfirmBuyDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.UI.Common.PriceView;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class ConfirmBuyDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x502c4ec
        // PORTED_RVA: 0x502c4f4
        [field: SerializeField]
        public CustomText Title { get; private set; }

        // PORTED_RVA: 0x502c4fc
        // PORTED_RVA: 0x502c504
        [field: SerializeField]
        public CustomText Description { get; private set; }

        // PORTED_RVA: 0x502c50c
        // PORTED_RVA: 0x502c514
        [field: SerializeField]
        public RewardCell RewardCell { get; private set; }

        // PORTED_RVA: 0x502c51c
        // PORTED_RVA: 0x502c524
        [field: SerializeField]
        public PriceView PriceView { get; private set; }

        // PORTED_RVA: 0x502c52c
        // PORTED_RVA: 0x502c534
        [field: SerializeField]
        public AdsButtonContainer AdsButton { get; private set; }

        // PORTED_RVA: 0x502c53c
        // PORTED_RVA: 0x502c544
        [field: SerializeField]
        public StateGroup ButtonsState { get; private set; }

        // PORTED_RVA: 0x502c54c
        public ConfirmBuyDialogContainer()
        {
        }
    }
}
