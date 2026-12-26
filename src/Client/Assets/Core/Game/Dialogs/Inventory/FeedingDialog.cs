// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.FeedingDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class FeedingDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        private FeedContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private Coroutine _priceAnimation;
        private IResource _lastFoodResource;
        private IResource _lastSpecialFoodResource;
        private Coroutine _updateTimersCoroutine;
        private string _specialFoodIconName;
        private Color _foodExpiredFontTimeColor;
        private Color _regularFoodFontTimeColor;
        private IInventoryCell _foodCell;
        private PetWorkbench _petWorkbench;

        // PORTED_RVA: 0x503c4f8
        public override string DialogId => "feeding";

        // PORTED_RVA: 0x503c538
        protected override void OnInit()
        {
            _specialFoodIconName = GetDialogParam<string>("special_food_icon");
        }

        // PORTED_RVA: 0x503c5b4
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x503c5cc
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<FeedContainer>("feed");
            _regularFoodFontTimeColor = _container.LastFoodTimerTitleLabel.color;
            _foodExpiredFontTimeColor = _container.OutOfFoodFontColor;
            List<string> priceStackIds = DialogDescription.ParamsNode.GetStringList("price_stack_ids");
            for (int i = 0; i < _container.PriceIcons.Count; i++)
            {
                _container.PriceIcons[i].sprite = Manager.LoadManager.GetSprite(Manager.References.InventoryStackViews[priceStackIds[i]].Sprite);
                _container.PriceIcons[i].SetNativeSize();
            }
            _container.Root.SetActive(true);
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            SceneController.SetEnableFog(false);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _buttonsHandler = new InventoryButtonsHandler(Manager, SceneController, InventoryUiController);
            _container.StackDropController.Init(Manager, InventoryUiController, priceStackIds);
            _container.StackDropController.OnDropStack += OnDropStack;
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(DialogDescription.Caption);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(DialogDescription.Icon);
            _container.TitleIcon.SetNativeSize();
            _lastFoodResource = Player.Resources[GetDialogParam<string>("last_food_resource")];
            _lastSpecialFoodResource = Player.Resources[GetDialogParam<string>("last_special_food_resource")];
            _container.SpecialFoodIcon.sprite = Manager.LoadManager.GetSprite(_specialFoodIconName);
            _foodCell = GetParam<IInventoryCell>("food_cell");
            _petWorkbench = GetParam<PetWorkbench>("workbench");
            UpdateTimerLabels();
            _updateTimersCoroutine = StartCoroutine(UpdateTimers());
        }

        // PORTED_RVA: 0x503d2f0
        private IEnumerator UpdateTimers()
        {
            while (true)
            {
                yield return new WaitForSeconds(1f);
                UpdateTimerLabels();
            }
        }

        // PORTED_RVA: 0x503cde8
        private void UpdateTimerLabels()
        {
            double foodEndTs = _lastFoodResource.GetAmount();
            double timeNow = Player.TimeNow;
            if (foodEndTs == 0.0 || double.IsInfinity(foodEndTs))
            {
                _container.TimerPanelGo.SetSafeActive(true);
                _container.LastFoodTimerLabel.text = "- - -";
                _container.LastFoodTimerLabel.color = _regularFoodFontTimeColor;
                _container.LastFoodTimerTitleLabel.enabled = true;
                _container.SpecialFoodPanelGo.SetSafeActive(false);
                return;
            }
            if (foodEndTs - timeNow < 0.0)
            {
                _container.LastFoodTimerTitleLabel.enabled = false;
                string expiredMessage = GetDialogParam<string>("food_expired_message");
                _container.LastFoodTimerLabel.text = string.IsNullOrEmpty(expiredMessage)
                    ? "Food Expired"
                    : LocalizationManager.GetTermTranslation(expiredMessage);
                _container.LastFoodTimerLabel.color = _foodExpiredFontTimeColor;
                _container.SpecialFoodPanelGo.SetSafeActive(false);
                return;
            }
            _container.TimerPanelGo.SetSafeActive(true);
            _container.LastFoodTimerLabel.text = TextHelper.ParsTime(foodEndTs - timeNow, true);
            _container.LastFoodTimerLabel.color = _regularFoodFontTimeColor;
            _container.LastFoodTimerTitleLabel.enabled = true;
            double specialFoodEndTs = _lastSpecialFoodResource.GetAmount();
            double specialRemaining = specialFoodEndTs - Player.TimeNow;
            if (specialRemaining < 0.0)
            {
                _container.SpecialFoodPanelGo.SetSafeActive(false);
                return;
            }
            _container.SpecialFoodPanelGo.SetSafeActive(true);
            _container.SpecialFoodTimerLabel.text = TextHelper.ParsTime(specialRemaining, true);
        }

        // PORTED_RVA: 0x503d384
        private void OnDropStack(IInventoryCell cell)
        {
            string stackId = cell.Stack.Id;
            int amount = cell.Stack.GetAmount();
            _foodCell.Add(cell.Stack);
            _petWorkbench.Feed(Player);
            cell.Clear();
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }
            _container.PriceIcon.sprite = Manager.LoadManager.GetSprite(Manager.References.InventoryStackViews[stackId].Sprite);
            _container.PriceIcon.SetNativeSize();
            _container.PriceIcon.enabled = true;
            _container.PriceLabel.enabled = true;
            _priceAnimation = StartCoroutine(AnimatePrice(amount, 0.3f));
        }

        // PORTED_RVA: 0x503d7e4
        private IEnumerator AnimatePrice(int amount, float duration)
        {
            _container.ScaleAnimation.StopAndReset();
            _container.ScaleAnimation.Play();
            float elapsed = 0f;
            while (elapsed < duration)
            {
                _container.PriceLabel.text = ((int)(amount - elapsed * amount / duration)).ToString();
                yield return new WaitForEndOfFrame();
                elapsed += Time.deltaTime;
            }
            ResetPrice();
            _priceAnimation = null;
        }

        // PORTED_RVA: 0x503d898
        private void ResetPrice()
        {
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
        }

        // PORTED_RVA: 0x503d8e0
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.Hide();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            if (_container != null)
            {
                _container.StackDropController.Dispose();
                _container.StackDropController.OnDropStack -= OnDropStack;
                _container = null;
            }
        }

        // PORTED_RVA: 0x503dcc8
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x503db6c
        private void InnerDispose()
        {
            if (_updateTimersCoroutine != null)
            {
                StopCoroutine(_updateTimersCoroutine);
                _updateTimersCoroutine = null;
            }
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
                ResetPrice();
                _priceAnimation = null;
            }
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
                _priceAnimation = null;
            }
            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
                _buttonsHandler = null;
            }
        }

        // PORTED_RVA: 0x503dcd0
        protected override void OnDispose()
        {
            if (InitedController)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x503dce0
        public FeedingDialog()
        {
        }
    }
}
