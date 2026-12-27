// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.EndGameShopDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.TrophyRoad;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using LdoeClient.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public class EndGameShopDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        [SerializeField]
        private EndGameShopDialogContainer _container;
        private EndGameShop _model;
        private EndGameShopDescription _description;
        private ResourceViewController _currencyViewController;
        private readonly List<EndGameShopCategoryController> _categories;
        private Coroutine _hideCoroutine;
        private TooltipModelView _tooltipModelView;
        private ResourceViewDescription _currencyResourceView;
        private readonly Selection<EndGameShopCategoryController> _selection;
        private EndGameShopBlockContainerPool _blockPool;
        private EndGameShopNewItemsTracker _newTracker;

        // PORTED_RVA: 0x4e18218
        public override string DialogId => "end_game_shop_dialog";

        // PORTED_RVA: 0x4e18258
        protected override void OnInit()
        {
            _model = (EndGameShop)Manager.Player.PlayerShops.GetShop("end_game_shop");
            _description = (EndGameShopDescription)Manager.References.PlayerShops["end_game_shop"];
            _model.TryToRedeliver(Manager);
            _tooltipModelView = Manager.ModelView.TooltipModelView;
            _currencyResourceView = Manager.References.ResourceViewDescriptions[_description.CurrencyResource];
            _newTracker = new EndGameShopNewItemsTracker("end_game_shop", _description.Version);
            _blockPool = new EndGameShopBlockContainerPool();
            InitCurrencyController();
            InitCategories();
            Attach();
        }

        // PORTED_RVA: 0x4e18730
        private void InitCurrencyController()
        {
            IResource currencyResource = Manager.Player.Resources.Get<IResource>(_description.CurrencyResource);
            _currencyViewController = new LimitedResourceViewController(
                Manager,
                _container.CurrencyResourceView,
                new LimitedResourceViewFormatter(),
                currencyResource.AsResourceProvider());
            _currencyViewController.Activate();
        }

        // PORTED_RVA: 0x4e188e0
        private void InitCategories()
        {
            int index = 0;
            foreach (string categoryId in _description.Categories.Keys)
            {
                EndGameShopCategoryDescription categoryDescription = _description.Categories[categoryId];
                EndGameShopCategoryButtonContainer buttonContainer = _container.CategoriesButtons[index];
                EndGameShopCategoryController categoryController = new EndGameShopCategoryController(
                    Manager,
                    _model,
                    _selection,
                    categoryDescription,
                    _container,
                    buttonContainer,
                    _blockPool);
                categoryController.SetNewTracker(_newTracker);
                categoryController.Activate();
                _categories.Add(categoryController);
                index++;
            }
        }

        // PORTED_RVA: 0x4e18dc0
        private void DisposeCategories()
        {
            foreach (EndGameShopCategoryController category in _categories)
            {
                category.Deactivate();
            }
            _categories.Clear();
        }

        // PORTED_RVA: 0x4e18f30
        protected override void OnShow()
        {
            InitNewNotify();
            Manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "shop_open", "window_open", 1, DialogId);
            _description.OpenDialogReward.Award(Manager.Player, Manager.EntityContext.Arguments);
            _selection.Item = _categories.FirstOrDefault();
        }

        // PORTED_RVA: 0x4e195d0
        protected override void OnHide()
        {
            _tooltipModelView.HideTooltip();
            _selection.Item?.Hide();
        }

        // PORTED_RVA: 0x4e1963c
        protected override void OnNativeReturn()
        {
            StartHidingDialog();
        }

        // PORTED_RVA: 0x4e196b8
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4e19640
        private void StartHidingDialog()
        {
            if (_hideCoroutine != null)
            {
                return;
            }

            DisposeNewNotify();
            _container.HideAnimation.PlayFromStart();
            _hideCoroutine = StartCoroutine(HideDelay());
        }

        // PORTED_RVA: 0x4e19740
        private void ShowTutorialDialog()
        {
            Dictionary<string, object> param = new Dictionary<string, object>();
            param["content_view"] = "end_game_shop_tutorial";
            param["analytics_category"] = "endgame_shop";
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", param));
        }

        // PORTED_RVA: 0x4e19104
        private void InitNewNotify()
        {
            _newTracker.BeginVisit();
            foreach (EndGameShopCategoryController category in _categories)
            {
                foreach ((string itemKey, string categoryId) in category.EnumerateItemDescriptions())
                {
                    _newTracker.RegisterCurrentItem(itemKey, categoryId);
                }
            }
            foreach (EndGameShopCategoryController category in _categories)
            {
                category.UpdateNewNotify(_newTracker);
            }
        }

        // PORTED_RVA: 0x4e196c0
        private void DisposeNewNotify()
        {
            _newTracker.CommitVisitedCategories();
        }

        // PORTED_RVA: 0x4e196d4
        private IEnumerator HideDelay()
        {
            yield return new WaitForSeconds(_container.HideAnimationDelay);
            CloseDialog();
        }

        // PORTED_RVA: 0x4e18bf4
        private void Attach()
        {
            _container.InfoButton.onClick.AddListener(ShowTutorialDialog);
            _container.CloseButton.onClick.AddListener(StartHidingDialog);
            _container.CurrencyResourceGuiClickController.AddOnTapAction(OnResourceTap);
            _selection.Selected += OnCategoryChanged;
        }

        // PORTED_RVA: 0x4e19e64
        private void Detach()
        {
            _container.InfoButton.onClick.RemoveListener(ShowTutorialDialog);
            _container.CloseButton.onClick.RemoveListener(StartHidingDialog);
            _container.CurrencyResourceGuiClickController.RemoveOnTapAction(OnResourceTap);
            _selection.Selected -= OnCategoryChanged;
        }

        // PORTED_RVA: 0x4e1a030
        private void OnCategoryChanged(
            Selection<EndGameShopCategoryController> self,
            EndGameShopCategoryController oldItem,
            EndGameShopCategoryController newItem)
        {
            oldItem?.Hide();
            if (newItem == null)
            {
                return;
            }

            UpdateAndMarkNewNotify(newItem);
            UpdateBackground(newItem);
            bool unlocked = newItem.Description.UnlockRequirement.Check(Manager.Player, Manager.EntityContext.Arguments);
            _container.LockBlockState.State = unlocked ? 1 : 0;
            if (!unlocked)
            {
                _container.LockTerm.Term = newItem.Description.LockTerm;
            }
            newItem.Show(HiddenDialogToken);
            Manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "shop_open", "shop_open", 1, newItem.Description.Id);
        }

        // PORTED_RVA: 0x4e1a230
        private void UpdateAndMarkNewNotify(EndGameShopCategoryController newItem)
        {
            _newTracker.MarkCategoryVisited(newItem.Description.Id);
            foreach (EndGameShopCategoryController category in _categories)
            {
                category.UpdateNewNotify(_newTracker);
            }
        }

        // PORTED_RVA: 0x4e1a388
        private void UpdateBackground(EndGameShopCategoryController category)
        {
            EndGameShopCategoryGradientsDescription gradients = category.Description.BackgroundGradients;
            _container.BackgroundGradient.Gradient.SetKeys(
                gradients.MainGradientColorItems.ToArray(),
                gradients.MainGradientAlphaItems.ToArray());
            _container.BackgroundGradient.SetVerticesDirty();
            _container.AdditionalGradient.Gradient.SetKeys(
                gradients.AdditionalGradientColorItems.ToArray(),
                gradients.AdditionalGradientAlphaItems.ToArray());
            _container.AdditionalGradient.SetVerticesDirty();
        }

        // PORTED_RVA: 0x4e1a57c
        private void OnResourceTap(PointerEventData eventData, bool state)
        {
            if (!state)
            {
                _tooltipModelView.HideTooltip();
            }
            else
            {
                Manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "endgame_shop_currency_click", string.Empty, 1, string.Empty);
                ShowResourceTooltip();
            }
        }

        // PORTED_RVA: 0x4e1a64c
        private void ShowResourceTooltip()
        {
            RectTransform rectTransform = (RectTransform)_container.CurrencyResourceGuiClickController.transform;
            Vector3 position = rectTransform.position;
            Vector3 offset = Vector3.up * rectTransform.rect.height * 0.5f;
            _tooltipModelView.ShowTooltip(_currencyResourceView.Name, _currencyResourceView.Description, position, offset);
        }

        // PORTED_RVA: 0x4e1a7bc
        protected override GameObject GetRoot() => _container.Root;

        // PORTED_RVA: 0x4e1a7d4
        private void StopHidingAnimation()
        {
            if (_hideCoroutine != null)
            {
                StopCoroutine(_hideCoroutine);
                _hideCoroutine = null;
            }
        }

        // PORTED_RVA: 0x4e1a818
        protected override void OnDispose()
        {
            Detach();
            _tooltipModelView.HideTooltip();
            _currencyViewController.Deactivate();
            StopHidingAnimation();
            DisposeCategories();
            _blockPool.Dispose();
            Manager.StartCoroutine(GCHelper.UnloadUnusedAssets());
        }

        // PORTED_RVA: 0x4e1a8d8
        public EndGameShopDialog()
        {
            _categories = new List<EndGameShopCategoryController>();
            _selection = new Selection<EndGameShopCategoryController>();
        }
    }
}
