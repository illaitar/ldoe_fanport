// PORTED_CLASS: Assets.Core.Game.Dialogs.NewBlueprints.NewBlueprintsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Assets.Core.Models.Resources;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.NewBlueprints
{
    public class NewBlueprintsDialog : ModalDialogController
    {
        public CustomText Title;
        public CustomText GoToResearchesButtonTitle;
        public Button GoToResearchButton;
        public List<BlueprintPreviewController> Blueprints;
        public GameObject LastBlueprintsGo;
        public CustomText LastBlueprintsLabel;
        private NewBlueprintsView _contentView;
        private Researches _researches;
        private IResource _shownRecipesCountResource;

        // PORTED_RVA: 0x4fada98
        protected override void OnInit()
        {
            base.OnInit();
            _researches = _manager.Player.Researches;
            _contentView = new NewBlueprintsView(_manager.References.Dialogs["new_blueprints"]);
            Attach();
        }

        // PORTED_RVA: 0x4fadd20
        private void Attach()
        {
            GoToResearchButton.onClick.AddListener(GoToResearch);
        }

        // PORTED_RVA: 0x4faddb0
        private void Detach()
        {
            GoToResearchButton.onClick.RemoveListener(GoToResearch);
        }

        // PORTED_RVA: 0x4fade40
        private void GoToResearch()
        {
            _manager.AnalyticsManager.SendWindowClick("craft");
            _manager.ModelView.DialogsModel.HideDialog();
            _manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", new Dictionary<string, object>()), false);
            Hide();
        }

        // PORTED_RVA: 0x4fadfa0
        protected override void OnShow()
        {
            base.OnShow();
            Title.text = LocalizationManager.GetTermTranslation(_contentView.Name);
            GoToResearchesButtonTitle.text = LocalizationManager.GetTermTranslation(_contentView.GoToResearchesButtonTitle);
            HideAll();
            ShowRecipes();
        }

        // PORTED_RVA: 0x4fae0a8
        private void HideAll()
        {
            foreach (BlueprintPreviewController blueprint in Blueprints)
            {
                blueprint.Dispose();
            }

            LastBlueprintsGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4fae1f4
        private void ShowRecipes()
        {
            List<RecipeViewDescription> recipes = new List<RecipeViewDescription>(Blueprints.Count);
            _shownRecipesCountResource = _manager.Player.Resources[_contentView.PreviousShownLevelResourceId];
            int index = (int)_shownRecipesCountResource.GetAmount();
            int newShownCount = 0;
            int extraRecipesCount = 0;

            while (index < _researches.SortedRecipes.Count - 1)
            {
                RecipeDescription recipe = _manager.References.Recipes[_researches.SortedRecipes[index].Id];
                IResearch research = _researches[recipe.Research];
                if (research.Description.Requirement.Check(_manager.Player)
                    && research.Discovered
                    && research.Description.CheckShow(_manager.Player))
                {
                    newShownCount = index + 1;
                    if (recipes.Count < Blueprints.Count)
                    {
                        recipes.Add(_manager.References.RecipesView[recipe.Id]);
                    }
                    else
                    {
                        extraRecipesCount++;
                    }
                }

                index++;
            }

            if (recipes.Count == 0)
            {
                return;
            }

            ShowRecipes(recipes);
            if (extraRecipesCount > 0)
            {
                ShowExtraRecipes(extraRecipesCount);
            }

            _shownRecipesCountResource.SetAmount(newShownCount);
        }

        // PORTED_RVA: 0x4fae918
        private void ShowRecipes(IReadOnlyList<RecipeViewDescription> recipesToShow)
        {
            for (int i = 0; i < recipesToShow.Count && i < Blueprints.Count; i++)
            {
                Blueprints[i].Init(_manager, recipesToShow[i].StackViewDescription);
            }
        }

        // PORTED_RVA: 0x4faeab4
        private void ShowExtraRecipes(int extraRecipesCount)
        {
            LastBlueprintsGo.SetSafeActive(true);
            string term = LocalizationManager.GetTermTranslation(_contentView.MoreRecipesText);
            LastBlueprintsLabel.text = string.IsNullOrEmpty(term) ? string.Empty : string.Format(term, extraRecipesCount);
        }

        // PORTED_RVA: 0x4faebb8
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4faebc8
        protected override void OnHide()
        {
            base.OnHide();
            HideAll();
        }

        // PORTED_RVA: 0x4faebe4
        public override void Dispose()
        {
            base.Dispose();
            Detach();
        }

        // PORTED_RVA: 0x4faec00
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4faec94
        public NewBlueprintsDialog()
        {
        }
    }
}
