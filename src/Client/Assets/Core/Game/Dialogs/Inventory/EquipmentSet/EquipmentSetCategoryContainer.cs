// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetCategoryContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public class EquipmentSetCategoryContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x50e1e50
        // PORTED_RVA: 0x50e1e58
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x50e1e60
        // PORTED_RVA: 0x50e1e68
        [field: SerializeField]
        public Button Button { get; private set; }

        // PORTED_RVA: 0x50e1e70
        // PORTED_RVA: 0x50e1e78
        [field: SerializeField]
        public StateElementBase ActiveState { get; private set; }

        // PORTED_RVA: 0x50e1e80
        // PORTED_RVA: 0x50e1e88
        [field: SerializeField]
        public CustomText Count { get; private set; }

        // PORTED_RVA: 0x50e1e90
        // PORTED_RVA: 0x50e1e98
        [field: SerializeField]
        public CategoryBestItem BestItemController { get; private set; }

        // PORTED_RVA: 0x50e1ea0
        // PORTED_RVA: 0x50e1ea8
        [field: SerializeField]
        public GameObject ScrollGO { get; private set; }

        // PORTED_RVA: 0x50e1eb0
        // PORTED_RVA: 0x50e1eb8
        [field: SerializeField]
        public Transform CellsRoot { get; private set; }

        // PORTED_RVA: 0x50e1ec0
        public EquipmentSetCategoryContainer()
        {
        }
    }
}
