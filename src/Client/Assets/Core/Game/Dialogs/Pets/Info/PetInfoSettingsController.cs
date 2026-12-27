// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.PetInfoSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.Info
{
    public class PetInfoSettingsController : ControllerBase
    {
        [Space]
        public GameObject Root;

        [Space]
        public Button RenameButton;
        public Button DismissButton;
        public Button BackgroundButton;

        private GameManager _manager;
        private IPetInventoryStack _stack;
        private InventoryCellController _cellController;
        private PetWorkbench _workbench;
        private PetsDialogViewDescription _view;

        // PORTED_RVA: 0x4ef2ec0
        public void Init(GameManager manager, PetWorkbench workbench, InventoryCellController cellController, PetsDialogViewDescription view)
        {
            _view = view;
            _cellController = cellController;
            _stack = (IPetInventoryStack)cellController.CellModel.Stack;
            _workbench = workbench;
            _manager = manager;

            RenameButton.onClick.AddListener(OnRenameClick);
            DismissButton.onClick.AddListener(OnDismissClick);
            BackgroundButton.onClick.AddListener(OnBackgroundClick);
        }

        // PORTED_RVA: 0x4ef3158
        private void OnDismissClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            if (_manager.Player.DogsModel.HasDogInventory(_stack.Uid.ToString()))
            {
                YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
                dialog.SetupParams(new Dictionary<string, object>
                {
                    ["name"] = "dog_crate_equipment_lock_name",
                    ["description"] = "dog_crate_equipment_lock_description",
                    ["buttons_state"] = 1
                });
                dialog.Show();
            }
            else
            {
                YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
                dialog.Setup(_view.DismissCaption, _view.DismissDescription, _view.DismissConfirm, true);
                dialog.AddOnConfirm(OnYesNoResult);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x4ef34d0
        private void OnYesNoResult(bool result)
        {
            if (!result || _cellController.CellModel.IsEmpty())
            {
                return;
            }

            Root.SetSafeActive(false);
            _workbench.RemovePet(_manager, _cellController.InventoryIndex, _cellController.InventoryCell);
        }

        // PORTED_RVA: 0x4ef35f8
        private void OnRenameClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            RenameDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<RenameDialogController>("rename");
            dialog.SetName(_stack.Name);
            dialog.AddOnConfirm(OnRenamingConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4ef37a0
        private void OnRenamingConfirmed(string newName)
        {
            Root.SetSafeActive(false);
            _stack.SetName(newName);
        }

        // PORTED_RVA: 0x4ef385c
        private void OnBackgroundClick()
        {
            if (Root.activeSelf)
            {
                Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4ef1770
        public void SetVisible(bool state)
        {
            if (Root.activeSelf != state)
            {
                Root.SetActive(state);
            }
        }

        // PORTED_RVA: 0x4ef177c
        public bool NativeReturn()
        {
            bool active = Root.activeSelf;
            if (active)
            {
                Root.SetSafeActive(false);
            }
            return active;
        }

        // PORTED_RVA: 0x4ef386c
        public override void Dispose()
        {
            RenameButton.onClick.RemoveListener(OnRenameClick);
            DismissButton.onClick.RemoveListener(OnDismissClick);
            BackgroundButton.onClick.RemoveListener(OnBackgroundClick);
        }

        // PORTED_RVA: 0x4ef39a4
        public PetInfoSettingsController()
        {
        }
    }
}
