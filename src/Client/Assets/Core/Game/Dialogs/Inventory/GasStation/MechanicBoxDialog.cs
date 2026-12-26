// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GasStation.MechanicBoxDialog
using System;
using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory.GasStation
{
    public class MechanicBoxDialog : DialogController
    {
        public InventoryUiController InventoryUiController;
        public Canvas InventoryCanvas;
        private BunkerHardReputationContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private MechanicBoxDescription _description;
        private UiHpHudManager _hudsManager;

        // PORTED_RVA: 0x50ce5a8
        public override string DialogId => "mechanic_box";

        // PORTED_RVA: 0x50ce5e8
        protected override void OnInit()
        {
            _hudsManager = new UiHpHudManager(Manager);
        }

        // PORTED_RVA: 0x50ce650
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<BunkerHardReputationContainer>("bunker_hard_reputation");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.MainSceneController.SetEnableFog(false);

            _container.PointsPanelGo.SetActive(true);
            _container.BunkerRewardsPanelGo.SetActive(true);
            _container.BunkerButtonsPanelGo.SetActive(false);
            _container.RewardsPanelGo.SetActive(false);
            _container.ButtonsPanelGo.SetActive(false);
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
            _container.PriceHintLabel.enabled = true;
            _container.ArrowIcon.enabled = false;
            _container.LevelAmountLabel.enabled = false;
            _container.StackDropController.Locked = false;

            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.MainSceneController, InventoryUiController);
            string contentViewId = GetParam<string>("content_view");
            ContentView contentView = Manager.References.ContentViews[contentViewId];
            _description = new MechanicBoxDescription(Manager, string.Empty, contentView.ParamsNode);
            _container.ReputationPriceStacksCollection.Init(Manager);
            _container.ReputationPriceStacksCollection.Draw(_description.StackImages);
            _container.StackDropController.Init(Manager, InventoryUiController, _description.PriceStackIds);

            _container.TitleLabel.text = LocalizationManager.GetTranslation(contentView.Name);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(contentView.Sprite);
            _container.TitleIcon.SetNativeSize();
            _container.Reward.Init(Manager);
            _container.Reward.Draw(_description.RewardStackId, _description.RewardIcon);
            _container.ReputationDescriptionLabel.text = LocalizationManager.GetTranslation(_description.RewardDescription);
            _container.ReputationCaptionLabel.text = LocalizationManager.GetTranslation(_description.RewardCaption);

            PrepareAnimation();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _description.Resource.AmountChanged += OnResourceChanged;
            _container.StackDropController.OnDropStack += OnDropStack;
        }

        // PORTED_RVA: 0x50cf0ec
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x50cee1c
        private void PrepareAnimation()
        {
            double amount = _description.Resource.GetAmount();
            double max = _description.ResourceMax.GetAmount();
            _container.ProgressBar.Duration = 1f;
            _container.ProgressBar.From = (float)(amount / max);
            _container.ProgressBar.To = (float)(amount / max);
            _container.ProgressBar.StopAndReset();

            _container.PointsCounterAnimation.Duration = 1f;
            _container.PointsCounterAnimation.StringFormat = "{0:0}/" + _description.ResourceMax.GetAmount().ToString();
            _container.PointsCounterAnimation.From = (float)_description.Resource.GetAmount();
            _container.PointsCounterAnimation.To = _container.PointsCounterAnimation.From;
            _container.PointsCounterAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x50cf104
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.MainSceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x50cf5ec
        private void OnResourceChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue < oldvalue || Math.Abs(oldvalue - newvalue) < 0.001f)
            {
                return;
            }

            _container.StackDropController.Locked = true;
            double amount = _description.Resource.GetAmount();
            double max = _description.ResourceMax.GetAmount();
            _description.Reward.Award(Manager.Player, Manager.EntityContext.Arguments);
            RecursiveProgressAnimation((float)(amount / max));
        }

        // PORTED_RVA: 0x50cf868
        private void RecursiveProgressAnimation(float progress, bool isFirstIteration = true)
        {
            _container.PointsCounterAnimation.Stop();
            _container.ProgressBar.Stop();
            if (isFirstIteration)
            {
                _container.PointsCounterAnimation.From = _container.PointsCounterAnimation.CurrentValue;
                _container.ProgressBar.From = _container.ProgressBar.Progress.fillAmount;
            }
            else
            {
                _container.PointsCounterAnimation.From = 0f;
                _container.ProgressBar.From = 0f;
            }

            float clampedProgress = Mathf.Clamp01(progress);
            _container.ProgressBar.To = clampedProgress;
            _container.PointsCounterAnimation.To = (float)Math.Round(_description.ResourceMax.GetAmount() * clampedProgress);
            if (progress >= 1f)
            {
                _container.ProgressBar.AddOnFinish(_ =>
                {
                    if (Manager.DialogController.CurrentUiController is BattleController battleController)
                    {
                        string label = _description.FinishProgressBarLabel.GetLabel(Manager.Player, Manager.EntityContext.Arguments);
                        _hudsManager.ShowHud(label, HpHudType.Quest, _container.HudPosition, InventoryCanvas, battleController.UiController.UiCamera, HpHudSettings.StandardSettings, _description.FinishProgressBarImage, true);
                    }

                    RecursiveProgressAnimation(progress - 1f, false);
                });
            }
            else
            {
                _container.ProgressBar.AddOnFinish(_ =>
                {
                    _container.StackDropController.Locked = false;
                });
            }

            _container.PointsCounterAnimation.Play();
            _container.ProgressBar.Play();
        }

        // PORTED_RVA: 0x50cfbac
        private void OnDropStack(IInventoryCell cell)
        {
            double added = Manager.References.StackToResourceExchanges[_description.StackToResourceConvertorId][cell.Stack.Id].Make(Manager.Player, cell);
            if (added <= 0.0)
            {
                return;
            }

            _description.Resource.SetAmount(added + _description.Resource.GetAmount());
        }

        // PORTED_RVA: 0x50cf2a8
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _hudsManager.Dispose();
            if (_description != null)
            {
                _description.Resource.AmountChanged -= OnResourceChanged;
            }

            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }

            _buttonsHandler = null;
            if (_container != null)
            {
                _container.StackDropController.Dispose();
                _container.StackDropController.OnDropStack -= OnDropStack;
                _container.ReputationPriceStacksCollection.Dispose();
                _container.Reward.Dispose();
                _container.ProgressBar.Stop();
                _container.PointsCounterAnimation.Stop();
                _container.PointsCounterAnimation.Format = string.Empty;
                _container.PointsCounterAnimation.StringFormat = string.Empty;
                _container = null;
            }
        }

        // PORTED_RVA: 0x50cfee0
        protected override void OnNativeReturn()
        {
            base.OnNativeReturn();
        }

        // PORTED_RVA: 0x50cfee8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x50cfeec
        public MechanicBoxDialog()
        {
        }
    }
}
