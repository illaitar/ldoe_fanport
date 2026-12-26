// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.RewardsListDialog.RewardsListDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;

namespace Client.Game.Dialogs.OverlayDialogs.RewardsListDialog
{
    public class RewardsListDialogContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x5124c1c
        // PORTED_RVA: 0x5124c24
        [field: SerializeField]
        public Transform CellsParent { get; private set; }

        // PORTED_RVA: 0x5124c2c
        // PORTED_RVA: 0x5124c34
        [field: SerializeField]
        public CustomText Title { get; private set; }

        // PORTED_RVA: 0x5124c3c
        // PORTED_RVA: 0x5124c44
        [field: SerializeField]
        public CustomText Description { get; private set; }

        // PORTED_RVA: 0x5124c4c
        public RewardsListDialogContainer()
        {
        }
    }
}
