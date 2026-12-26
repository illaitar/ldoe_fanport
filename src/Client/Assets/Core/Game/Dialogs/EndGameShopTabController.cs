// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopTabController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopTabController : IController
    {
        private const string ClickSoundId = "sounds_interface_main_click";
        private const int SelectedStateCount = 2;
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly EndGameShopCategoryDescription _category;
        private readonly EndGameShopTabContainer _view;
        private readonly Stack<EndGameShopTabContainer> _viewStock;

        // PORTED_RVA: 0x4d6d664
        public EndGameShopTabController(
            GameManager manager,
            EndGameShopDialogModel model,
            EndGameShopCategoryDescription category,
            EndGameShopTabContainer view,
            Stack<EndGameShopTabContainer> viewStock)
        {
            _manager = manager;
            _model = model;
            _category = category;
            _view = view;
            _viewStock = viewStock;
        }

        // PORTED_RVA: 0x4d6d6f4
        public void Activate()
        {
            Sprite icon = _manager.LoadManager.GetSprite(_category.ButtonIcon);
            if (_view.Icon != null)
            {
                _view.Icon.style.backgroundImage = icon != null ? Background.FromSprite(icon) : new StyleBackground(StyleKeyword.Null);
            }

            if (_view.Text != null)
            {
                _view.Text.Term = _category.ButtonText;
            }

            _view.clicked += OnClicked;
            _model.CategorySelection.Selected += OnCategorySelected;
            _model.NewItems.Changed += RefreshNewNotify;
            RefreshSelection();
            RefreshNewNotify();
        }

        // PORTED_RVA: 0x4d6db68
        public void Deactivate()
        {
            _view.clicked -= OnClicked;
            _model.CategorySelection.Selected -= OnCategorySelected;
            _model.NewItems.Changed -= RefreshNewNotify;
            _view.RemoveFromHierarchy();
            _viewStock.Push(_view);
        }

        // PORTED_RVA: 0x4d6dcf8
        private void OnClicked()
        {
            if (_model.CategorySelection.Item == _category)
            {
                return;
            }

            if (_manager.SoundManager != null && _manager.SoundManager.IsInited)
            {
                _manager.SoundManager.PlaySound(ClickSoundId);
            }

            _model.CategorySelection.Item = _category;
        }

        // PORTED_RVA: 0x4d6de08
        private void OnCategorySelected(
            Selection<EndGameShopCategoryDescription> self,
            EndGameShopCategoryDescription oldItem,
            EndGameShopCategoryDescription newItem)
        {
            RefreshSelection();
            RefreshNewNotify();
        }

        // PORTED_RVA: 0x4d6da30
        private void RefreshSelection()
        {
            UiToolkitViewUtils.SetStateClass(
                _view,
                "egs-tab--selected-state",
                _model.CategorySelection.Item != _category ? 1 : 0,
                SelectedStateCount);
        }

        // PORTED_RVA: 0x4d6daac
        private void RefreshNewNotify()
        {
            bool hasNotify = _model.NewItems.HasCategoryNotify(_category.Id);
            UiToolkitViewUtils.SetDisplayed(_view.Notify, hasNotify);
            if (!hasNotify)
            {
                return;
            }

            UiToolkitViewUtils.SetText(_view.NotifyCount, _model.NewItems.GetNewCount(_category.Id).ToString());
        }
    }
}
