// PORTED_CLASS: Assets.Core.Game.Dialogs.BikeControlsButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs
{
    public class BikeControlsButtonController : ControllerBase
    {
        public int Id;
        [Space]
        public Button Button;
        public Image Background;
        public CustomText Label;

        private Selection<BikeControlsButtonController> _selection;
        private BikeSettingsParamsContainer _paramsContainer;

        // PORTED_RVA: 0x4d21c1c
        public void Init(Selection<BikeControlsButtonController> selection, BikeSettingsParamsContainer paramsContainer)
        {
            _paramsContainer = paramsContainer;
            _selection = selection;
            AttachSelection();
            AttachButton();
            CallInited();
        }

        // PORTED_RVA: 0x4d21da0
        private void OnClicked()
        {
            LdoePlayerPrefs.SetInt("bike_controls", Id);
            _selection.Item = this;
        }

        // PORTED_RVA: 0x4d21e40
        private void OnSettingSelected(Selection<BikeControlsButtonController> self, BikeControlsButtonController olditem, BikeControlsButtonController newitem)
        {
            bool isSelected = newitem == this;
            Button.interactable = !isSelected;
            Background.sprite = isSelected ? _paramsContainer.ActiveImage : _paramsContainer.InactiveImage;
            Label.color = isSelected ? _paramsContainer.ActiveTextColor : _paramsContainer.InactiveTextColor;
        }

        // PORTED_RVA: 0x4d21c6c
        private void AttachSelection()
        {
            _selection.Selected += OnSettingSelected;
        }

        // PORTED_RVA: 0x4d21f50
        private void DetachSelection()
        {
            _selection.Selected -= OnSettingSelected;
        }

        // PORTED_RVA: 0x4d21d10
        private void AttachButton()
        {
            Button.onClick.AddListener(OnClicked);
        }

        // PORTED_RVA: 0x4d21ff4
        private void DetachButton()
        {
            Button.onClick.RemoveListener(OnClicked);
        }

        // PORTED_RVA: 0x4d22084
        public override void Dispose()
        {
            if (InitedController)
            {
                DetachSelection();
                DetachButton();
                CallDisposed();
            }
        }

        // PORTED_RVA: 0x4d220b4
        public BikeControlsButtonController()
        {
        }
    }
}
