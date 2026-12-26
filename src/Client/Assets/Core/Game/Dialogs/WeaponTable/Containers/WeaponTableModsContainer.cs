// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Containers.WeaponTableModsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.WeaponTable.Containers
{
    public class WeaponTableModsContainer : MonoBehaviour
    {
        public ModeSlotsController ModeSlots;
        public TableModeItemsController ModeItems;
        public WeaponStatsController WeaponStats;
        public Weapon3DModelController Weapon3DModel;
        public WeaponTableNotifyController Notify;
        public Button ApplyPresetButton;
        public Button SavePresetButton;
        public Button ApplyPresetToInventoryButton;
        public Button ApplyButton;

        [SerializeField]
        private UIElementObject _uiElementObject;

        // PORTED_RVA: 0x4db9e28
        public string UiId => _uiElementObject.Id;

        // PORTED_RVA: 0x4dc7548
        public WeaponTableModsContainer()
        {
        }
    }
}
