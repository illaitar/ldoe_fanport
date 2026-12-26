// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardSetView
using Assets.Core.Game.Dialogs.Inventory.EquipmentSet;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class RewardSetView : MonoBehaviour
    {
        // PORTED_RVA: 0x4f1c670
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x4f1c680
        [field: SerializeField]
        public Localize SetName { get; private set; }

        // PORTED_RVA: 0x4f1c690
        [field: SerializeField]
        public EquipmentSetItemController HeadItem { get; private set; }

        // PORTED_RVA: 0x4f1c6a0
        [field: SerializeField]
        public EquipmentSetItemController ChestItem { get; private set; }

        // PORTED_RVA: 0x4f1c6b0
        [field: SerializeField]
        public EquipmentSetItemController LegsItem { get; private set; }

        // PORTED_RVA: 0x4f1c6c0
        [field: SerializeField]
        public EquipmentSetItemController BootsItem { get; private set; }

        // PORTED_RVA: 0x4f1c6d0
        public RewardSetView()
        {
        }
    }
}
