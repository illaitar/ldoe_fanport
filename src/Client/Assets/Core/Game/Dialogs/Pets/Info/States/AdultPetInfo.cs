// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Info.States.AdultPetInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Pets;
using Extensions;
using I2.Loc;
using Utils;

namespace Assets.Core.Game.Dialogs.Pets.Info.States
{
    public class AdultPetInfo : PetInfoBase
    {
        private readonly AdsButtonController _adsButtonController;
        private readonly IDictionary<string, object> _petDialogParams;
        private IPetInventoryStack _petStack;
        private DogUiController _petUiController;

        // PORTED_RVA: 0x4ef04e8
        public AdultPetInfo(
            GameManager manager,
            PetInfoContainer container,
            PetsDialogViewDescription view,
            PetWorkbench workbench,
            InventoryViewModel inventoryViewModel,
            AdsButtonController adsButtonController,
            IDictionary<string, object> param)
            : base(manager, container, view, workbench, inventoryViewModel)
        {
            _adsButtonController = adsButtonController;
            _petDialogParams = param;
        }

        // PORTED_RVA: 0x4ef410c
        public override void Activate(IInventoryCell cell)
        {
            base.Activate(cell);
            _petStack = (IPetInventoryStack)cell.Stack;
            cell.Stack.Changed += OnStackChanged;

            Container.AdultPanelGo.SetSafeActive(true);
            Container.PuppyPanelGo.SetSafeActive(false);
            Container.EmptyPanelGo.SetSafeActive(false);
            Container.NameGo.SetSafeActive(true);
            Container.PetPlacerGo.SetSafeActive(true);
            _adsButtonController.SetVisibility(false);
            Container.RaiseButtonGo.SetSafeActive(false);

            Container.AdultRankLabel.text = string.Format(
                LocalizationManager.GetTermTranslation(View.RankLabel, true),
                TextHelper.ArabicToRoman(_petStack.Rank + 1));

            IRequirement foodRequirement = Manager.References.Requirements[View.FoodRequirementId].Requirement;
            bool isTempLock = Cell is PetInventoryCell;
            Container.PetInfoPerks.Init(Manager, _petStack.Perks, foodRequirement, !isTempLock);
            Container.PetInfoSettings.Init(Manager, PetWorkbench, InventoryViewModel.Slots[cell], View);
            Container.SettingsButtonGo.SetSafeActive(!isTempLock);

            Container.AllPerksButton.onClick.AddListener(OnAllPerksClick);
            Container.EquipButton.onClick.AddListener(OnEquipButtonClick);

            _petUiController = PetDrawHelper.GetPetUiController<DogUiController>(Manager, _petStack, Container.AdultPetRoot, false);
            _petUiController.SetSitAnimation();
            Container.EquipButtonState.State = DogsModelDescription.IsTrueFriend(_petStack) ? 1 : 0;
            UpdateName();
        }

        // PORTED_RVA: 0x4ef49d8
        private void OnStackChanged(IInventoryStack stack)
        {
            UpdateName();
        }

        // PORTED_RVA: 0x4ef4914
        private void UpdateName()
        {
            Container.NameLabel.text = _petStack.Name;
        }

        // PORTED_RVA: 0x4ef49dc
        private void OnAllPerksClick()
        {
            if (Manager.ModelView.DialogsModel.OverlayDialogs.IsShow("dog_abilities"))
            {
                return;
            }

            ModalDialogController dialog = (ModalDialogController)Manager.ModelView.DialogsModel.OverlayDialogs.Get("dog_abilities");
            dialog.SetupParams(new Dictionary<string, object>
            {
                ["dog_stack"] = _petStack
            });
            dialog.Show();
        }

        // PORTED_RVA: 0x4ef4bdc
        private void OnEquipButtonClick()
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                ["dog_stack"] = _petStack
            };
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("dog_dialog", parameters));
            Manager.ModelView.DialogsModel.AddActionOnHiddenCurrentDialog(OnHideDogDialog);
        }

        // PORTED_RVA: 0x4ef4d98
        private void OnHideDogDialog(string dialogId)
        {
            Manager.ModelView.DialogsModel.RemoveActionOnHiddenCurrentDialog(OnHideDogDialog);
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("pets", _petDialogParams));
        }

        // PORTED_RVA: 0x4ef4ed0
        public override void Deactivate()
        {
            if (_petUiController != null)
            {
                _petUiController.Dispose();
            }

            if (Cell != null && !Cell.IsEmpty())
            {
                Cell.Stack.Changed -= OnStackChanged;
            }

            Container.PetInfoPerks.Dispose();
            Container.PetInfoSettings.Dispose();
            Container.AllPerksButton.onClick.RemoveListener(OnAllPerksClick);
            Container.EquipButton.onClick.RemoveListener(OnEquipButtonClick);
        }
    }
}
