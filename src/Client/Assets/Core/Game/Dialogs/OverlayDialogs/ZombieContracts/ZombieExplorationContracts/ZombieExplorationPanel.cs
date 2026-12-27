// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.ZombieExplorationPanel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.Descriptions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.ZombieContracts.Descriptions;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts;
using Assets.Core.Models.ZombieContracts.ZombieExplorationContracts.Descriptions;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts
{
    public class ZombieExplorationPanel : ControllerBase
    {
        [Space]
        public GameObject GlowGo;
        public GameObject OverGo;
        public GameObject ProgressGo;
        public GameObject CatchGo;
        public GameObject ExplorationGo;

        [Space]
        public CanvasGroup RecipesGroup;

        [Space]
        public CustomText Count;
        public CustomText Percent;
        public CustomText OverPoints;

        [Space]
        public StateCustomTextColor PercentColorState;

        [Space]
        public LabelNotifyController InventoryNotification;
        public LabelNotifyController NotificationSuccess;

        [Space]
        public Button ExploreButton;

        [Space]
        public SpriteFeelAnimation ExploreAnimation;

        [Space]
        public ZombieExplorationRecipeItem[] RecipeItems;

        private GameManager _manager;
        private ZombieExplorationContractModel _model;
        private Descriptions<ZombieExplorationRecipeDescription> _recipe;
        private readonly Dictionary<string, int> _items = new Dictionary<string, int>(3);

        // PORTED_RVA: 0x4f221dc
        public void Init(GameManager manager, ZombieExplorationContractsDialogViewDescription dialogView, ZombieExplorationContractModel model)
        {
            _model = model;
            _manager = manager;
            _recipe = _manager.References.ZombieExplorationContracts.Recipes[_model.Description.RecipeId];
            int index = 0;
            foreach (KeyValuePair<string, ZombieExplorationRecipeDescription> pair in _recipe)
            {
                ZombieExplorationRecipeItem item = RecipeItems[index];
                item.Init(_manager, pair.Value, InventoryNotification);
                item.Changed += OnRecipeItemsChanged;
                index++;
            }

            OverPoints.text = dialogView.OverPoints;
            ExploreButton.gameObject.SetSafeActive(true);
            OnRecipeItemsChanged();
            if (!_model.Explored)
            {
                ZombieContractViewDescription view = _manager.References.ZombieExplorationContractsView[_model.GetDescription().Id];
                int count = (int)_manager.Player.Resources[dialogView.CountResourceId].GetAmount();
                Count.text = string.Format("{0}/{1}", count, view.AmountMax);
            }

            CatchGo.SetSafeActive(!_model.Explored);
            ExplorationGo.SetSafeActive(_model.Explored);
            RecipesGroup.interactable = _model.Explored;
            ExploreButton.onClick.AddListener(OnExploreButtonClick);
        }

        // PORTED_RVA: 0x4f22cfc
        public void AnimateExploration()
        {
            ProgressGo.SetSafeActive(true);
            ExploreAnimation.AddOnFinish(_ => ProgressGo.SetActive(false));
            ExploreAnimation.Play();
        }

        // PORTED_RVA: 0x4f23b38
        private void OnRecipeItemsChanged()
        {
            int percent = 0;
            foreach (ZombieExplorationRecipeItem item in RecipeItems)
            {
                percent += item.Amount * item.Description.Percent;
            }

            GlowGo.SetSafeActive(percent >= 100);
            PercentColorState.State = percent >= 100 ? 1 : 0;
            ExploreButton.interactable = percent > 0;
            SetPercent(percent);
        }

        // PORTED_RVA: 0x4f23c04
        private void SetPercent(int percent)
        {
            Percent.text = string.Format("{0}%", percent);
        }

        // PORTED_RVA: 0x4f23c98
        private void OnExploreButtonClick()
        {
            if (_manager.Player.Character.Inventories.FreeCellsCount() == 0)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                InventoryNotification.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full", true));
                return;
            }

            _manager.SoundManager.PlaySound("sounds_character_craft_success");
            _items.Clear();
            foreach (ZombieExplorationRecipeItem recipeItem in RecipeItems)
            {
                _items[recipeItem.Description.Id] = recipeItem.Amount;
            }

            (bool success, bool over) = _manager.Player.ZombieExplorationContracts.ExploreContract(_model, _items);
            NotificationSuccess.Show(LocalizationManager.GetTermTranslation(success ? "season_10_research_success" : "season_10_research_fail", true));
            OverGo.SetSafeActive(over);
            ExploreButton.gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x4f23fd0
        public override void Dispose()
        {
            ExploreButton.onClick.RemoveListener(OnExploreButtonClick);
            foreach (ZombieExplorationRecipeItem item in RecipeItems)
            {
                item.Changed -= OnRecipeItemsChanged;
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x4f241b8
        public ZombieExplorationPanel()
        {
        }
    }
}
