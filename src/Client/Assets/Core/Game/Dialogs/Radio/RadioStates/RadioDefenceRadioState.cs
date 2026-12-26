// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioStates.RadioDefenceRadioState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.UI.Common.ResourceView.ResourceProviders;
using Extensions;
using Utils;

namespace Assets.Core.Game.Dialogs.Radio.RadioStates
{
    public sealed class RadioDefenceRadioState : RadioState
    {
        private const int LaunchPanelState = 0;
        private const int UpdatePanelState = 1;
        private const string RefillAnalyticsPlace = "halloween_26_defense";
        private const string RadioDialogId = "radio";
        private const string AttemptsFormat = "{0}/{1}";
        private const string NoAttemptsFormat = "<color=#FF6666>{0}</color>/{1}";

        private int _shownResetSeconds = -1;
        private bool _refillPending;
        private ResourceViewController _refillCurrencyViewController;

        // PORTED_RVA: 0x4ed35fc
        // PORTED_RVA: 0x4ed3604
        public RadioDefenceModel Model { get; private set; }

        // PORTED_RVA: 0x4ed360c
        public override string ContentStateName => ContentStateEvent;

        // PORTED_RVA: 0x4ed364c
        public override void Init(string key, GameManager manager, Arguments arguments, RadioStateViewDescription viewDescription, RadioDialogContainer container)
        {
            base.Init(key, manager, arguments, viewDescription, container);
            string contentViewId = viewDescription.ContentViewId;
            if (!string.IsNullOrEmpty(contentViewId) && manager.References.ContentViews.TryGetValue(contentViewId, out var contentView))
            {
                RadioDefenceStateViewDescription stateViewDescription = new RadioDefenceStateViewDescription(contentView.ParamsNode);
                Model = new RadioDefenceModel(manager, arguments, stateViewDescription);
                Model.Changed += RefreshPanel;
            }
        }

        // PORTED_RVA: 0x4ed3ac8
        public override void Set()
        {
            base.Set();
            PlaySound();
            UpdateMarker(true);
            _radioDialogContainer.ActivateButton.Button.onClick.AddListener(OnActivateClick);
            _radioDialogContainer.ChooseDifficultyButton.onClick.AddListener(OnChooseDifficultyClick);
            _shownResetSeconds = -1;
            ActivateRefillCurrencyView();
            if (Model != null)
            {
                Model.Refresh();
            }

            RefreshPanel();
        }

        // PORTED_RVA: 0x4ed3ed4
        public override void Unset()
        {
            _radioDialogContainer.ActivateButton.Button.onClick.RemoveListener(OnActivateClick);
            _radioDialogContainer.ChooseDifficultyButton.onClick.RemoveListener(OnChooseDifficultyClick);
            DeactivateRefillCurrencyView();
            base.Unset();
        }

        // PORTED_RVA: 0x4ed3c08
        private void ActivateRefillCurrencyView()
        {
            DeactivateRefillCurrencyView();
            if (Model != null)
            {
                string refillCurrencyId = Model.RefillCurrencyId;
                if (!string.IsNullOrEmpty(refillCurrencyId))
                {
                    _refillCurrencyViewController = new ResourceViewController(
                        _manager,
                        _radioDialogContainer.RefillCurrencyView,
                        new SimpleResourceViewFormatter(),
                        new GeneralizedResourceProviderController(_manager, refillCurrencyId));
                    _refillCurrencyViewController.Activate();
                }
            }
        }

        // PORTED_RVA: 0x4ed3fe4
        private void DeactivateRefillCurrencyView()
        {
            if (_refillCurrencyViewController != null)
            {
                _refillCurrencyViewController.Deactivate();
                _refillCurrencyViewController = null;
            }
        }

        // PORTED_RVA: 0x4ed40d0
        public override void Tick()
        {
            if (Model != null)
            {
                int seconds = (int)Model.AttemptsResetIn.TotalSeconds;
                if (seconds != _shownResetSeconds)
                {
                    _shownResetSeconds = seconds;
                    _radioDialogContainer.ResetTimer.text = TextHelper.ParsTime(seconds);
                }
            }
        }

        // PORTED_RVA: 0x4ed3d48
        private void RefreshPanel()
        {
            if (Model == null)
            {
                return;
            }

            int attemptsLeft = Model.AttemptsLeft;
            _radioDialogContainer.DefencePanelState.State = attemptsLeft < 1 ? UpdatePanelState : LaunchPanelState;
            string format = attemptsLeft > 0 ? AttemptsFormat : NoAttemptsFormat;
            _radioDialogContainer.AttemptsCount.text = string.Format(format, Model.AttemptsLeft, Model.AttemptsMax);
            _radioDialogContainer.RefillPriceText.text = ((int)Model.RefillPrice).ToString();
            RefreshDifficulty();
        }

        // PORTED_RVA: 0x4ed41c4
        private void RefreshDifficulty()
        {
            if (Model.Selected == null)
            {
                return;
            }

            int selectedLevel = Model.SelectedLevel;
            RadioDifficultyLevelDrawer.Draw(_radioDialogContainer.DifficultyLevel, Model, selectedLevel, Model.BasePower);
            RadioDefenceRewards.Draw(
                _manager,
                _radioDialogContainer.UnlockItemRewardGroup,
                _radioDialogContainer.UnlockItemRewardCells,
                Model.GetFirstVictoryLoot(selectedLevel),
                _arguments,
                Model.IsCompleted(selectedLevel));

            IReward victoryLoot = Model.GetVictoryLoot(selectedLevel);
            if (victoryLoot != null)
            {
                List<SingleRewardInfo> rewards = RewardInfoCalculator.GetInfo(victoryLoot, _manager, _arguments).ToList();
                _radioDialogContainer.InboxItemRewardGroup.SetSafeActive(rewards.Count > 0);
                if (rewards.Count > 0)
                {
                    RewardsDrawer.DrawRewards(_manager, _radioDialogContainer.InboxItemRewardCells, rewards);
                }
            }
            else
            {
                _radioDialogContainer.InboxItemRewardGroup.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4ed42d8
        private void OnChooseDifficultyClick()
        {
            if (Model == null)
            {
                return;
            }

            string selectDialogId = Model.ViewDescription.SelectDialogId;
            if (string.IsNullOrEmpty(selectDialogId))
            {
                return;
            }

            RadioChooseDifficultyDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<RadioChooseDifficultyDialog>(selectDialogId);
            if (dialog != null)
            {
                dialog.Setup(Model, _arguments);
                dialog.Show();
            }
        }

        // PORTED_RVA: 0x4ed4394
        private void OnActivateClick()
        {
            if (Model == null || _refillPending)
            {
                return;
            }

            if (Model.AttemptsLeft > 0)
            {
                if (Model.TryStart())
                {
                    RequestClose();
                }
            }
            else
            {
                TryRefillAttempts();
            }
        }

        // PORTED_RVA: 0x4ed441c
        private void TryRefillAttempts()
        {
            if (!Model.CanRefillAttempts)
            {
                return;
            }

            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            dialog.SetResource(Model.RefillCurrencyId);
            dialog.SetText(Model.ViewDescription.RefillConfirmContentViewId, ((int)Model.RefillPrice).ToString());
            dialog.AddOnConfirm(OnRefillConfirmed);
            dialog.Show();
        }

        // PORTED_RVA: 0x4ed4598
        private void OnRefillConfirmed(bool agreed)
        {
            if (!agreed || Model == null)
            {
                return;
            }

            if (Model.CanRefillAttempts && Model.CanAffordRefill)
            {
                _refillPending = true;
                SetActivateButtonInteractable(false);
                if (!Model.TryRefillAttempts(RefillAnalyticsPlace, OnRefillExecuted, OnRefillFailed))
                {
                    _refillPending = false;
                    SetActivateButtonInteractable(true);
                }
            }
            else
            {
                ShowShop();
            }
        }

        // PORTED_RVA: 0x4ed48b4
        private void OnRefillExecuted()
        {
            _refillPending = false;
            if (Model != null)
            {
                SetActivateButtonInteractable(true);
                RefreshPanel();
            }
        }

        // PORTED_RVA: 0x4ed489c
        private void OnRefillFailed()
        {
            _refillPending = false;
            if (Model != null)
            {
                SetActivateButtonInteractable(true);
            }
        }

        // PORTED_RVA: 0x4ed46ec
        private void ShowShop()
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            dictionary.Add("category", "money");
            dictionary.Add("action", new System.Action(ReopenRadioDialog));
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", dictionary);
        }

        // PORTED_RVA: 0x4ed48e0
        private void ReopenRadioDialog()
        {
            _manager.ModelView.DialogsModel.ShowDialogAsync(new Manager.ModelViews.DialogParams(RadioDialogId));
        }

        // PORTED_RVA: 0x4ed486c
        private void SetActivateButtonInteractable(bool value)
        {
            _radioDialogContainer.ActivateButton.Button.interactable = value;
        }

        // PORTED_RVA: 0x4ed49ac
        public override void Dispose()
        {
            DeactivateRefillCurrencyView();
            if (Model != null)
            {
                Model.Changed -= RefreshPanel;
                Model.Dispose();
                Model = null;
            }
        }

        // PORTED_RVA: 0x4ece5d0
        public RadioDefenceRadioState()
        {
        }
    }
}
