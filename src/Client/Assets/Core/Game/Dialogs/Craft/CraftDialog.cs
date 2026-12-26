// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.CraftDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using I2.Loc;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Recipe;
using Assets.Core.Extensions;

namespace Assets.Core.Game.Dialogs.Craft
{
    public class CraftDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public CraftDialogContainer Container;
        private CraftViewModel _craftViewModel;
        private Coroutine _updateRecipeRoutine;
        private IEnumerable<RecipeDescription> _recipes;

        public override string DialogId
        {
            // PORTED_RVA: 0x52147a8
            get => "craft";
        }

        // PORTED_RVA: 0x52147e8
        protected override void OnInit()
        {
            _craftViewModel = Manager.ModelView.CraftViewModel;
            _recipes = Container.RecipeCategoryFilterController.GetFilteredRecipes(Manager.Player.Researches.SortedRecipes);
            Container.DescriptionPanelController.Init(Manager, SceneController, _craftViewModel);
            Container.RecipeCategoryFilterController.Init(Manager, _craftViewModel);
            Container.ResearchItemsPanelController.Init(Manager, _craftViewModel, _recipes);
            Container.RecipeCategoryFilterController.FilterChanged += OnFilterChanged;
            Container.CloseButton.onClick.AddListener(CloseDialog);
            _craftViewModel.AnimateSelection += OnAnimateCraft;
            _craftViewModel.Notify.Selected += OnNotify;
        }

        // PORTED_RVA: 0x5215560
        protected override void OnDialogsControllerChanged()
        {
            Container.DescriptionPanelController.Container.CraftButtonController.SetSceneController(SceneController);
        }

        // PORTED_RVA: 0x521565c
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x5215674
        private void OnFilterChanged()
        {
            Container.ResearchItemsPanelController.Init(Manager, _craftViewModel, _recipes);
            if (!Container.RecipeCategoryFilterController.IsFilteredRecipe(_craftViewModel.RecipeSelection.Item))
            {
                var first = _recipes.FirstOrDefault();
                if (first == null)
                {
                    return;
                }
                _craftViewModel.RecipeSelection.Item = first;
            }
            Container.ResearchItemsPanelController.SetScrollPosition(_craftViewModel.RecipeSelection.Item);
        }

        // PORTED_RVA: 0x52158a0
        private void OnNotify(Selection<string> self, string oldItem, string newItem)
        {
            Container.LabelNotifyController.Show(newItem);
        }

        // PORTED_RVA: 0x5215930
        private void OnAnimateCraft(RecipeDescription recipeDescription)
        {
            Container.DescriptionPanelController.Container.CraftButtonController.Container.ButtonImage.SetAlpha(0.5f);
            Container.DescriptionPanelController.Container.CraftButtonController.Container.ButtonImage.enabled = false;
            Container.DescriptionPanelController.Container.CraftButtonController.Container.ButtonLabel.enabled = false;
            Container.CraftProgressBarGo.SetActive(true);
            Container.DescriptionPanelController.Container.CraftCountSliderController.Container.SetInteractionState(false);
            Container.CraftBarImage.fillAmount = 0f;
            Container.ContentGroup.interactable = false;
            var stackName = Manager.References.RecipesView[recipeDescription.Id].StackViewDescription.Name;
            StartCoroutine(AnimateCraft(stackName));
        }

        // PORTED_RVA: 0x5215b1c
        private IEnumerator AnimateCraft(string itemName)
        {
            int count = _craftViewModel.CraftAmount;
            while (Container.CraftBarImage.fillAmount < 1f)
            {
                Container.CraftBarImage.fillAmount += Time.deltaTime;
                yield return new WaitForEndOfFrame();
            }
            _craftViewModel.Notify.Item = string.Format("{0}: <color=#31f5db>{1}</color>", LocalizationManager.GetTermTranslation(itemName), count);
            Unblock();
        }

        // PORTED_RVA: 0x5215bcc
        private void Unblock()
        {
            Container.DescriptionPanelController.Container.CraftButtonController.Container.ButtonImage.SetAlpha(1f);
            Container.DescriptionPanelController.Container.CraftButtonController.Container.ButtonImage.enabled = true;
            Container.DescriptionPanelController.Container.CraftButtonController.Container.ButtonLabel.enabled = true;
            Container.DescriptionPanelController.Container.CraftCountSliderController.Container.SetInteractionState(true);
            Container.DescriptionPanelController.Container.CraftCountSliderController.ResetSliderCount();
            Container.CraftProgressBarGo.SetActive(false);
            Container.ContentGroup.interactable = true;
        }

        // PORTED_RVA: 0x5215d70
        protected override void OnShow()
        {
            SetActiveCameraDrag(false);
            Unblock();
            Container.ResearchItemsPanelController.Init(Manager, _craftViewModel, _recipes);
            Container.Root.SetActive(true);
            string recipeId = GetParam<string>("recipe_id");
            if (recipeId == null)
            {
                Container.RecipeCategoryFilterController.ResetCategory();
                _craftViewModel.RecipeSelection.Item = _recipes.FirstOrDefault();
            }
            else
            {
                _craftViewModel.RecipeSelection.Item = Manager.References.Recipes[recipeId];
            }
            Container.ResearchItemsPanelController.SetScrollPosition(_craftViewModel.RecipeSelection.Item);
            Container.ResearchItemsPanelController.UpdateScrollItems();
            Container.DescriptionPanelController.Show();
            Manager.Player.Character.Inventories.InventoryChanged += OnInventoryChanged;
            Manager.Player.Character.Equip.InventoryChanged += OnInventoryChanged;
            Manager.AnalyticsManager.OpenCraftDialogWindow();
        }

        // PORTED_RVA: 0x5216314
        private void OnInventoryChanged(IInventories inventories)
        {
            if (_craftViewModel.RecipeSelection.Item != null && _updateRecipeRoutine == null)
            {
                _updateRecipeRoutine = StartCoroutine(UpdateRecipe());
            }
        }

        // PORTED_RVA: 0x52163a4
        private IEnumerator UpdateRecipe()
        {
            yield return new WaitForEndOfFrame();
            Container.DescriptionPanelController.UpdatePriceView(_craftViewModel.RecipeSelection.Item);
            _updateRecipeRoutine = null;
        }

        // PORTED_RVA: 0x5216438
        protected override void OnHide()
        {
            SetActiveCameraDrag(true);
            Manager.Player.Character.Inventories.InventoryChanged -= OnInventoryChanged;
            Manager.Player.Character.Equip.InventoryChanged -= OnInventoryChanged;
            StopAllCoroutines();
            _updateRecipeRoutine = null;
            Manager.ModelView.TooltipModelView.HideTooltip();
            Container.ResearchItemsPanelController.Dispose();
            Container.DescriptionPanelController.Hide();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x52166b0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x52166b8
        protected override void OnDispose()
        {
            StopAllCoroutines();
            _updateRecipeRoutine = null;
            Manager.Player.Character.Inventories.InventoryChanged -= OnInventoryChanged;
            Manager.Player.Character.Equip.InventoryChanged -= OnInventoryChanged;
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (Container.LabelNotifyController != null)
            {
                Container.LabelNotifyController.Dispose();
            }
            if (_craftViewModel != null)
            {
                _craftViewModel.AnimateSelection -= OnAnimateCraft;
                _craftViewModel.Notify.Selected -= OnNotify;
            }
            _craftViewModel = null;
            Container.RecipeCategoryFilterController.FilterChanged -= OnFilterChanged;
            Container.ResearchItemsPanelController.Dispose();
            Container.RecipeCategoryFilterController.Dispose();
            Container.DescriptionPanelController.Dispose();
        }

        // PORTED_RVA: 0x5216bd0
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5216bd8
        public CraftDialog()
        {
        }
    }
}
