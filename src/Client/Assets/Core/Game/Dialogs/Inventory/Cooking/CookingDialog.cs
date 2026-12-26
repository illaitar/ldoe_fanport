// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.CookingDialog
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Builder.Workbench.View;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking
{
    public class CookingDialog : ConversionDialog
    {
        private const string TypeParam = "type";
        private string _type;
        private string _tipStartTerm;
        private string _tipFuelTerm;
        private string _tipInProgressTerm;
        private string _tipReadyTerm;

        // PORTED_RVA: 0x50f5758
        public override string DialogId => "cooking";

        // PORTED_RVA: 0x50f5798
        protected override void OnShow()
        {
            SetupTipTerms();
            base.OnShow();
            UpdateTip();
            UpdateRecipesNewBadge();
            Manager.AnalyticsManager.CustomTrack(true, true, "cooking", "window_open", _workbench.Description.Id);
        }

        // PORTED_RVA: 0x50f5954
        private void SetupTipTerms()
        {
            _type = GetParam<string>(TypeParam, _type ?? DialogId);
            IDictionary<string, object> node = DialogDescription.Params.TryGetNode(_type);
            _tipStartTerm = node.GetString("tip_start_term", string.Empty);
            _tipFuelTerm = node.GetString("tip_fuel_term", string.Empty);
            _tipInProgressTerm = node.GetString("tip_inprogress_term", string.Empty);
            _tipReadyTerm = node.GetString("tip_ready_term", string.Empty);
        }

        // PORTED_RVA: 0x50f5d20
        private void UpdateRecipesNewBadge()
        {
            if (_container == null || _container.RecipesNewBadge == null)
            {
                return;
            }

            if (!_workbench.Description.RecipeFavoritesEnabled)
            {
                _container.RecipesNewBadge.SetActive(false);
                return;
            }

            PlayerStorageModel storage = Manager.Player.PlayerStorages.GetModel("recipe_book");
            HashSet<string> seen = new HashSet<string>();
            if (storage.PropertiesNode.TryGetValue("seen", out object seenObj) && seenObj is List<object> seenList)
            {
                foreach (object item in seenList)
                {
                    seen.Add(item.ToString());
                }
            }

            int count = 0;
            foreach (string recipeId in _workbench.Description.Recipes.Keys)
            {
                IWorkbenchRecipeDescription recipe = Manager.References.WorkbenchRecipes[recipeId];
                if (recipe.CheckVisibility(Manager.Player) && !seen.Contains(recipeId))
                {
                    count++;
                }
            }

            _container.RecipesNewBadge.SetActive(count > 0);
            if (count > 0 && _container.RecipesNewCount != null)
            {
                _container.RecipesNewCount.text = count == 1
                    ? LocalizationManager.GetTermTranslation("ui_new_only_label")
                    : count.ToString();
            }
        }

        // PORTED_RVA: 0x50f675c
        protected override void UpdateCurrentPanel(IWorkbenchView workbenchView)
        {
            _currentPanel = _container.LargePanel;
            _container.LargePanel.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x50f67a4
        protected override void OnWorkbenchFail()
        {
        }

        // PORTED_RVA: 0x50f67a8
        protected override void OnAttach()
        {
            _workbench.Changed += OnCookingStateChanged;
            _workbench.InventoriesChanged += OnCookingStateChanged;
            Manager.ModelView.DialogsModel.OverlayDialogHidden += OnOverlayDialogHidden;
            Manager.ModelView.RecipeUnlockModelView.RecipeUnlocked += OnRecipeUnlocked;
        }

        // PORTED_RVA: 0x50f69fc
        protected override void OnDetach()
        {
            _workbench.Changed -= OnCookingStateChanged;
            _workbench.InventoriesChanged -= OnCookingStateChanged;
            Manager.ModelView.DialogsModel.OverlayDialogHidden -= OnOverlayDialogHidden;
            Manager.ModelView.RecipeUnlockModelView.RecipeUnlocked -= OnRecipeUnlocked;
        }

        // PORTED_RVA: 0x50f6c54
        private void OnOverlayDialogHidden(string dialogId)
        {
            if (dialogId == "conversion_recipes")
            {
                UpdateRecipesNewBadge();
            }
        }

        // PORTED_RVA: 0x50f6cc8
        private void OnRecipeUnlocked()
        {
            UpdateRecipesNewBadge();
        }

        // PORTED_RVA: 0x50f6ccc
        private void OnCookingStateChanged(IWorkbench workbench)
        {
            UpdateTip();
        }

        // PORTED_RVA: 0x50f5b04
        private void UpdateTip()
        {
            if (_container.TipLabel == null)
            {
                return;
            }

            string term;
            if (_workbench.Working)
            {
                term = _tipInProgressTerm;
            }
            else if (!_workbench.OutputInventories.IsEmpty())
            {
                term = _tipReadyTerm;
            }
            else if (HasMatchingRecipe())
            {
                term = _tipFuelTerm;
            }
            else
            {
                term = _tipStartTerm;
            }

            _container.TipLabel.SetTerm(term);
        }

        // PORTED_RVA: 0x50f6cd0
        private bool HasMatchingRecipe()
        {
            var inputInventories = _workbench.InputInventories;
            foreach (var pair in _workbench.Description.Recipes)
            {
                IWorkbenchRecipeDescription recipe = Manager.References.WorkbenchRecipes[pair.Key];
                if (recipe.CheckToWork(Manager.Player) && recipe.Price.All(p => inputInventories.GetStackAmount(p.Item1) >= p.Item2.GetValue()))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x50f7320
        public CookingDialog()
        {
        }
    }
}
