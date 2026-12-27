// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Breeding.PetsBreedingDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.Pets.NewPuppy;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Pets.Breeding
{
    public class PetsBreedingDialog : DialogController
    {
        public PetsBreedingDialogContainer Container;
        private readonly Selection<IInventoryCell> _maleSelection = new Selection<IInventoryCell>();
        private readonly Selection<IInventoryCell> _femaleSelection = new Selection<IInventoryCell>();
        private readonly Selection<IInventoryCell> _perksSelection = new Selection<IInventoryCell>();
        private PetWorkbench _workbench;
        private PetsBreedingDialogDescription _description;
        private Arguments _arguments;

        // PORTED_RVA: 0x4efac04
        public override string DialogId => "pets_breeding";

        // PORTED_RVA: 0x4efc480
        private bool MaleAndFemaleAreSelected => _maleSelection.Item != null && _femaleSelection.Item != null;

        // PORTED_RVA: 0x4efac44
        protected override void OnInit()
        {
            _description = new PetsBreedingDialogDescription(string.Empty, DialogDescription.Params);
            Container.MalePreview.Init(Manager, _maleSelection, _perksSelection);
            Container.FemalePreview.Init(Manager, _femaleSelection, _perksSelection);
            _arguments = new Arguments();
            _arguments.AddEntity("location", Manager.LocationsManager.Current);
            Attach();
        }

        // PORTED_RVA: 0x4efb06c
        private void Attach()
        {
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.BreedingButton.Button.onClick.AddListener(OnBreedingClick);
            Container.DropChanceInfoButton.onClick.AddListener(ShowDropChancesInfo);
            _maleSelection.Selected += OnDogSelected;
            _femaleSelection.Selected += OnDogSelected;
        }

        // PORTED_RVA: 0x4efb270
        private void Detach()
        {
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.BreedingButton.Button.onClick.RemoveListener(OnBreedingClick);
            Container.DropChanceInfoButton.onClick.RemoveListener(ShowDropChancesInfo);
            _maleSelection.Selected -= OnDogSelected;
            _femaleSelection.Selected -= OnDogSelected;
        }

        // PORTED_RVA: 0x4efb474
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _workbench = GetParam<PetWorkbench>("workbench");
            UpdateGenderLists();
            UpdateBreedingButtonState();
            UpdateDropChancesInfoButtonState();
            UpdateRangFilter();
            Container.MalePreview.ModelRenderer.StartRender(false);
            Container.FemalePreview.ModelRenderer.StartRender(false);
        }

        // PORTED_RVA: 0x4efc1b4
        protected override void OnHide()
        {
            Container.MalePreview.ModelRenderer.InterruptRender();
            Container.FemalePreview.ModelRenderer.InterruptRender();
            InnerDispose();
            if (Container.Root.activeSelf)
            {
                Container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4efc290
        private void OnDogSelected(Selection<IInventoryCell> self, IInventoryCell oldItem, IInventoryCell newItem)
        {
            UpdateBreedingButtonState();
            UpdateDropChancesInfoButtonState();
            UpdateRangFilter();
        }

        // PORTED_RVA: 0x4efbf20
        private void UpdateRangFilter()
        {
            if (_maleSelection.Item == null && _femaleSelection.Item == null)
            {
                SetFilter(-1, string.Empty);
                return;
            }

            if (_maleSelection.Item != null && _femaleSelection.Item != null)
            {
                return;
            }

            IInventoryCell selectedCell = _maleSelection.Item ?? _femaleSelection.Item;
            if (selectedCell.IsEmpty())
            {
                return;
            }

            if (selectedCell.Stack is PetInventoryStack petStack)
            {
                SetFilter(petStack.Rank, petStack.Description.Breed);
            }
        }

        // PORTED_RVA: 0x4efc2b0
        private void SetFilter(int rang, string type = "")
        {
            Container.MaleList.SetFilter(rang, type);
            Container.FemaleList.SetFilter(rang, type);
        }

        // PORTED_RVA: 0x4efbcf0
        private void UpdateBreedingButtonState()
        {
            Container.BreedingButton.Button.interactable = MaleAndFemaleAreSelected;
        }

        // PORTED_RVA: 0x4efbd20
        private void UpdateDropChancesInfoButtonState()
        {
            if (!MaleAndFemaleAreSelected)
            {
                Container.DropChanceState.State = 0;
                return;
            }

            IAmount stateAmount = Manager.References.Amounts[_description.ShowDropChancesInfoStateId].Amount;
            Container.DropChanceState.State = (int)stateAmount.Generate(Manager.Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4efc4e8
        private void OnBreedingClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            IPetInventoryStack maleStack = (IPetInventoryStack)_maleSelection.Item.Stack;
            IPetInventoryStack femaleStack = (IPetInventoryStack)_femaleSelection.Item.Stack;

            if (Manager.Player.DogsModel.HasDogInventory(maleStack.Uid.ToString()) ||
                Manager.Player.DogsModel.HasDogInventory(femaleStack.Uid.ToString()))
            {
                YesNoDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("general_yes_no");
                dialog.SetupParams(new Dictionary<string, object>
                {
                    ["name"] = "dog_crate_equipment_lock_name",
                    ["description"] = "dog_crate_family_lock_description",
                    ["buttons_state"] = 1
                });
                dialog.Show();
                return;
            }

            if (_workbench == null)
            {
                return;
            }

            InventoriesAddInfo addInfo = _workbench.CouplePets(Manager, _maleSelection.Item, _femaleSelection.Item, _perksSelection.Item);
            if (!addInfo.Result)
            {
                return;
            }

            ChildPetInventoryStack puppyStack = (ChildPetInventoryStack)addInfo.AddedCellInfo.Cell.Stack;
            NewPuppyDialogController dialogPuppy = Manager.ModelView.DialogsModel.OverlayDialogs.Get<NewPuppyDialogController>("new_puppy");
            dialogPuppy.Show();
            dialogPuppy.SetNewPuppy(puppyStack);
            UpdateGenderLists();
        }

        // PORTED_RVA: 0x4efb578
        private void UpdateGenderLists()
        {
            Container.MaleList.Dispose();
            Container.FemaleList.Dispose();

            List<IInventoryCell> males = new List<IInventoryCell>();
            List<IInventoryCell> females = new List<IInventoryCell>();

            if (_workbench != null)
            {
                foreach (IInventory inventory in _workbench.OutputInventories.InventoryParts)
                {
                    foreach (IInventoryCell cell in inventory.Cells)
                    {
                        if (cell.IsEmpty() || cell.Stack is ChildPetInventoryStack)
                        {
                            continue;
                        }

                        PetInventoryStack petStack = (PetInventoryStack)cell.Stack;
                        if (petStack.Gender == 0)
                        {
                            males.Add(cell);
                        }
                        else
                        {
                            females.Add(cell);
                        }
                    }
                }
            }

            Container.MaleList.Init(Manager, males, _maleSelection, _description.DogBreedingCellPrefab);
            Container.FemaleList.Init(Manager, females, _femaleSelection, _description.DogBreedingCellPrefab);
            _maleSelection.Item = null;
            _femaleSelection.Item = null;
        }

        // PORTED_RVA: 0x4efce88
        private void ShowDropChancesInfo()
        {
            if (Manager.ModelView.DialogsModel.OverlayDialogs.IsShow("dog_abilities"))
            {
                return;
            }

            ModalDialogController dialog = (ModalDialogController)Manager.ModelView.DialogsModel.OverlayDialogs.Get("dog_abilities");
            dialog.SetupParams(new Dictionary<string, object>
            {
                ["dog_stack"] = _maleSelection.Item?.Stack,
                ["show_next_rank_chance"] = true
            });
            dialog.Show();
        }

        // PORTED_RVA: 0x4efd164
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4efd16c
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4efc228
        private void InnerDispose()
        {
            Manager.ModelView.TooltipModelView.HideTooltip();
            Container.MaleList.Dispose();
            Container.FemaleList.Dispose();
        }

        // PORTED_RVA: 0x4efd184
        protected override void OnDispose()
        {
            Detach();
            InnerDispose();
            Container.MalePreview.Dispose();
            Container.FemalePreview.Dispose();
        }

        // PORTED_RVA: 0x4efd1d8
        public PetsBreedingDialog()
        {
        }
    }
}
