// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BunkerHardReputationDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using Assets.Core.Models.Actions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.Resources;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class BunkerHardReputationDialog : DialogController
    {
        public string Key;
        public InventoryUiController InventoryUiController;
        private BunkerHardReputationContainer _container;
        private InventoryButtonsHandler _buttonsHandler;
        private IExperienceResource _expResource;
        private BunkerHardReputationViewDescription _view;
        private IActionDescription _rewardAction;
        private bool _levelChanged;
        private Coroutine _priceAnimation;
        private IResource _lvlResourse;
        private IResource _countResourse;

        // PORTED_RVA: 0x5025f0c
        public override string DialogId
        {
            get => Key;
        }

        // PORTED_RVA: 0x5028774
        public BunkerHardReputationDialog()
        {
        }

        // PORTED_RVA: 0x5025f14
        protected override GameObject GetRoot()
        {
            return _container.Root;
        }

        // PORTED_RVA: 0x5025f2c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5025f30
        protected override void OnShow()
        {
            _container = InventoryUiController.Container.Get<BunkerHardReputationContainer>("bunker_hard_reputation");
            _container.Root.SetActive(true);
            InventoryUiController.Show();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            DialogsController.SceneController.SetEnableFog(false);

            _container.TraderPanel.SetSafeActive(false);
            _container.PointsPanelGo.SetSafeActive(false);
            _container.BunkerButtonsPanelGo.SetSafeActive(true);
            _container.BunkerRewardsPanelGo.SetSafeActive(true);
            _container.ButtonsPanelGo.SetSafeActive(false);
            _container.RewardsPanelGo.SetSafeActive(false);

            _container.LevelAmountLabel.enabled = true;
            _container.ReputationDescriptionLabel.enabled = true;
            _container.ProgressBar.Duration = 1f;

            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            _container.TakeButton.Button.onClick.AddListener(OnTakeClick);
            _container.RewardsListButton.Button.onClick.AddListener(ShowRewardsList);

            _view = new BunkerHardReputationViewDescription(DialogDescription.Params);
            _rewardAction = Manager.References.Actions[_view.RewardActionId];
            _expResource = Player.Resources.Get<IExperienceResource>(_view.ExperienceResourceId);
            _lvlResourse = Player.Resources[_view.LevelResourceId];
            _countResourse = Player.Resources[_view.CountResourceId];
            _container.ProgressBar.Duration = 1f;

            _buttonsHandler = new InventoryButtonsHandler(Manager, DialogsController.SceneController, InventoryUiController);
            _expResource.AmountChanged += OnExpResourceChanged;
            _lvlResourse.AmountChanged += OnLvlResourseChanged;
            _container.LevelAmountLabel.text = (_lvlResourse.GetAmount() + 1.0).ToString();

            _container.StackDropController.Init(Manager, InventoryUiController, _view.PriceStackIds);
            _container.StackDropController.OnDropStack += OnDropStack;

            _container.ReputationCaptionLabel.text = LocalizationManager.GetTermTranslation("ui_inventory_reputation_title", true, 0, true, false, null, null, true);
            _container.ReputationDescriptionLabel.text = LocalizationManager.GetTermTranslation("ui_inventory_character_level", true, 0, true, false, null, null, true);
            _container.TitleLabel.text = LocalizationManager.GetTermTranslation(DialogDescription.Name, true, 0, true, false, null, null, true);
            _container.TitleIcon.sprite = Manager.LoadManager.GetSprite(DialogDescription.Sprite);
            _container.TitleIcon.SetNativeSize();

            _container.ReputationPriceStacksCollection.Init(Manager);
            _container.ReputationPriceStacksCollection.Draw(_view.PriceStackIds);

            UpdateView(true);
            PrepareTakeButton();
            UpdateTakeButton();
            ResetPrice();
        }

        // PORTED_RVA: 0x5027094
        protected override void OnHide()
        {
            _container.Root.SetActive(false);
            InventoryUiController.Hide();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            DialogsController.SceneController.SetEnableFog(true);
            InnerDispose();
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5027688
        private void ShowRewardsList()
        {
            BunkerHardReputationRewardsDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<BunkerHardReputationRewardsDialog>("rewards_list");
            dialog.Setup(_view);
            dialog.Show();
        }

        // PORTED_RVA: 0x5027728
        private void OnLvlResourseChanged(IResource resource, double oldvalue, double newvalue)
        {
            _container.LevelAmountLabel.text = (newvalue + 1.0).ToString();
        }

        // PORTED_RVA: 0x5026a94
        private void UpdateView(bool immediate)
        {
            float percent = CalculateExperiencePercent();
            if (!immediate)
            {
                _container.ProgressBar.Stop();
                _container.ProgressBar.From = _container.ProgressBar.Progress.fillAmount;
                if (_levelChanged)
                {
                    _levelChanged = false;
                    _container.ProgressBar.To = 1f;
                    _container.StackDropController.Locked = true;
                    _container.ProgressBar.AddOnFinish(_ => UpdateTakeButton());
                }
                else
                {
                    _container.ProgressBar.To = percent;
                }

                _container.ProgressBar.Play();
                return;
            }

            _container.ProgressBar.From = _rewardAction.Check(Player) ? 1f : percent;
            _container.ProgressBar.To = _container.ProgressBar.From;
            _container.ProgressBar.StopAndReset();
            _container.ProgressBar.Play(true);
        }

        // PORTED_RVA: 0x502777c
        private float CalculateExperiencePercent()
        {
            int curLevelIndex = _expResource.CurrentLevelIndex;
            int prevExp = curLevelIndex == 0 ? 0 : _expResource.GetExperienceAmount(curLevelIndex - 1);
            int nextExp = _expResource.GetExperienceAmount(curLevelIndex);
            int curExp = (int)_expResource.GetAmount();
            return 1f - (float)(nextExp - curExp) / (float)(nextExp - prevExp);
        }

        // PORTED_RVA: 0x50279b8
        private void OnTakeClick()
        {
            string rewardKey = (_countResourse.GetAmount() + 1.0).ToString();
            bool isModification = _view.Rewards.ContainsKey(rewardKey) && _view.Rewards[rewardKey].IsModification;
            if (!isModification && Player.Character.Inventories.CellsCount() == Player.Character.Inventories.OccupiedCellsCount())
            {
                _container.NotEnoughSpaceAnimation.Play();
                return;
            }

            if (!_rewardAction.Check(Player))
            {
                return;
            }

            _rewardAction.Make(Player);
            if (_view.Rewards.ContainsKey(rewardKey) && _view.Rewards[rewardKey].IsModification)
            {
                NewModificationDialog modDialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<NewModificationDialog>("new_modification");
                modDialog.Setup(Manager, _view.Rewards[rewardKey]);
                modDialog.Show();
            }

            PrepareTakeButton();
            _container.ProgressBar.From = 0f;
            if (_rewardAction.Check(Player))
            {
                _container.ProgressBar.To = 1f;
                _container.ProgressBar.StopAndReset();
                _container.ProgressBar.AddOnFinish(_ => UpdateTakeButton());
            }
            else
            {
                _container.ProgressBar.To = CalculateExperiencePercent();
                _container.ProgressBar.StopAndReset();
                UpdateTakeButton();
            }

            _container.ProgressBar.Play();
        }

        // PORTED_RVA: 0x5027f44
        private void OnDropStack(IInventoryCell cell)
        {
            string stackId = cell.Stack.Id;
            int amount = cell.Stack.GetAmount();
            Manager.References.StackToResourceExchanges["default"][cell.Stack.GetDescription().Id].Make(Manager.Player, cell);
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }

            string spriteId = Manager.References.InventoryStackViews[stackId].Sprite;
            _container.PriceIcon.sprite = Manager.LoadManager.GetSprite(spriteId);
            _container.PriceIcon.SetNativeSize();
            _container.PriceIcon.enabled = true;
            _container.PriceLabel.enabled = true;
            _container.PriceHintLabel.enabled = false;
            _priceAnimation = StartCoroutine(AnimatePrice(amount, 0.3f));
        }

        // PORTED_RVA: 0x5028464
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

        // PORTED_RVA: 0x5027030
        private void ResetPrice()
        {
            _container.PriceIcon.enabled = false;
            _container.PriceLabel.enabled = false;
            _container.PriceHintLabel.enabled = true;
        }

        // PORTED_RVA: 0x5028518
        private void OnExpResourceChanged(IResource resource, double oldValue, double newValue)
        {
            int curLevelIndex = _expResource.CurrentLevelIndex;
            int recountedLevelIndex = _expResource.RecountedLevelIndex;
            if (curLevelIndex != recountedLevelIndex)
            {
                _levelChanged = true;
                _expResource.LevelUp(Player, recountedLevelIndex);
            }

            if (newValue < oldValue)
            {
                return;
            }

            UpdateView(false);
        }

        // PORTED_RVA: 0x5026c90
        private void PrepareTakeButton()
        {
            string rewardKey = (_countResourse.GetAmount() + 1.0).ToString();
            _container.Reward.Init(Manager);
            if (_view.Rewards.ContainsKey(rewardKey))
            {
                BunkerHardReputationRewardViewDescription reward = _view.Rewards[rewardKey];
                _container.Reward.Draw(reward.RewardIcon, reward.StackId);
                _container.ArrowIcon.enabled = reward.IsModification;
            }
            else
            {
                _container.Reward.Draw(_view.DefaultRewardStackId, _view.DefaultRewardIcon);
                _container.ArrowIcon.enabled = false;
            }

            _container.TakeButton.ChangeInteractable(false);
            _container.GlowGo.SetSafeActive(false);
            _container.NotEnoughSpaceAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x5026f04
        private void UpdateTakeButton()
        {
            bool canTake = _rewardAction.Check(Player);
            _container.StackDropController.Locked = canTake;
            _container.PriceHintGo.SetSafeActive(!canTake);
            _container.RewardHintGo.SetSafeActive(canTake);
            _container.TakeButton.ChangeInteractable(canTake);
            _container.GlowGo.SetSafeActive(canTake);
        }

        // PORTED_RVA: 0x50286e8
        protected override void OnNativeReturn()
        {
            if (Manager.ModelView.DialogsModel.OverlayDialogs.IsShow("rewards_list"))
            {
                return;
            }

            CloseDialog();
        }

        // PORTED_RVA: 0x5027238
        private void InnerDispose()
        {
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            if (_priceAnimation != null)
            {
                StopCoroutine(_priceAnimation);
            }

            _priceAnimation = null;

            if (_expResource != null)
            {
                _expResource.AmountChanged -= OnExpResourceChanged;
            }

            if (_lvlResourse != null)
            {
                _lvlResourse.AmountChanged -= OnLvlResourseChanged;
            }

            if (_buttonsHandler != null)
            {
                _buttonsHandler.Dispose();
            }

            _buttonsHandler = null;

            if (_container == null)
            {
                return;
            }

            _container.RewardsListButton.Button.onClick.RemoveListener(ShowRewardsList);
            _container.StackDropController.Dispose();
            _container.StackDropController.OnDropStack -= OnDropStack;
            _container.TakeButton.Button.onClick.RemoveListener(OnTakeClick);
            _container.ReputationPriceStacksCollection.Dispose();
            _container.Reward.Dispose();
            _container.ProgressBar.StopAndReset();
            _container = null;
        }

        // PORTED_RVA: 0x5028770
        protected override void OnDispose()
        {
            InnerDispose();
        }
    }
}
