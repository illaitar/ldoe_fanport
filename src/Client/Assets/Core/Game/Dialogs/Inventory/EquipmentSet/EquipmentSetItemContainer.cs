// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetItemContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public class EquipmentSetItemContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x50e3354
        // PORTED_RVA: 0x50e335c
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x50e3364
        // PORTED_RVA: 0x50e336c
        [field: SerializeField]
        public Transform Transform { get; private set; }

        // PORTED_RVA: 0x50e3374
        // PORTED_RVA: 0x50e337c
        [field: SerializeField]
        public Image Image { get; private set; }

        // PORTED_RVA: 0x50e3384
        public EquipmentSetItemContainer()
        {
        }
    }
}
