// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetStatDiffNotifyContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public class EquipmentSetStatDiffNotifyContainer : MonoBehaviour
    {
        [SerializeField]
        private StateElementBase _newValeState;

        // PORTED_RVA: 0x50e5750
        // PORTED_RVA: 0x50e5758
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x50e5760
        // PORTED_RVA: 0x50e5768
        [field: SerializeField]
        public Image StatIcon { get; private set; }

        // PORTED_RVA: 0x50e5770
        // PORTED_RVA: 0x50e5778
        [field: SerializeField]
        public CustomText OldValue { get; private set; }

        // PORTED_RVA: 0x50e5780
        // PORTED_RVA: 0x50e5788
        [field: SerializeField]
        public CustomText NewVale { get; private set; }

        // PORTED_RVA: 0x50e519c
        public void UpdateIcon(Sprite sprite)
        {
            StatIcon.sprite = sprite;
        }

        // PORTED_RVA: 0x50e56b8
        public void UpdateView(double oldValue, double newValue)
        {
            OldValue.text = oldValue.ToString();
            NewVale.text = newValue.ToString();
            _newValeState.State = newValue < oldValue ? 1 : 0;
        }

        // PORTED_RVA: 0x50e5790
        public EquipmentSetStatDiffNotifyContainer()
        {
        }
    }
}
