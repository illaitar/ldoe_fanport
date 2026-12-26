// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker.ActivitiesTicketsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine.UI;
using Utils;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker
{
    public class ActivitiesTicketsDialog : ModalDialogController
    {
        public CustomText ActivityHeader;
        public CustomText ActivityDescription;
        public CustomText CurrencyHeader;
        public CustomText CurrencyDescription;
        public CustomText CurrencyAmount;
        public CustomText AttemptsText;
        public Image CurrencyIcon;
        public Button CancelButton;

        private IAmount _currentAttemptsAmount;
        private Arguments _args = new Arguments();
        private IActionDescription _startActionDescription;
        private string _stackId;
        private IInventories _characterInventories;
        private string _currencyRequired;
        private ISyncPriceAction _skipActionDescription;
        private string _placeAnalitycs;
        private string _confirmResetContentId;
        private string _activityCooldownText;
        private string _attemptsText;
        private double _endEventTs;
        private bool _isTimerActive;
        private IAmount _maxAttemptsAmount;
        private IServerCommandModel _commandModel;
        private string _startActivitySound;
        private string _ticketsSound;

        // PORTED_RVA: 0x4fa934c
        protected override void OnInit()
        {
            base.OnInit();
            _commandModel = _manager.Player.ServerCommandModel;
        }

        // PORTED_RVA: 0x4fa9388
        public void Setup(string contentId, string activityId)
        {
            ContentView content = _manager.References.ContentViews[contentId];
            _args.Clear();
            _args.AddEntity("player", _manager.Player);
            _args.AddEntity("location", _manager.LocationsManager.Current);
            _characterInventories = _manager.Player.Character.Inventories;
            UpdateDataFromContentView(activityId, content);
            ConfirmButton.interactable = _startActionDescription.Check(_manager.Player);
            Attach();
        }

        // PORTED_RVA: 0x4fa9584
        private void UpdateDataFromContentView(string activityId, ContentView content)
        {
            IDictionary<string, object> paramsNode = content.ParamsNode;
            IDictionary<string, object> activityNode = paramsNode.GetNode("activities").GetNode(activityId);
            _placeAnalitycs = paramsNode.GetString("analytics_buy_coins", string.Empty);
            _ticketsSound = paramsNode.GetString("tickets_sound", string.Empty);
            _confirmResetContentId = paramsNode.GetString("confirm_reset_dialog_content_id", string.Empty);
            _attemptsText = LocalizationManager.GetTranslation(paramsNode.GetString("attempts_term", string.Empty), true);
            _activityCooldownText = LocalizationManager.GetTranslation(paramsNode.GetString("activity_cooldown_term", string.Empty), true);
            _stackId = activityNode.GetString("stack_id", string.Empty);
            _startActionDescription = _manager.References.Actions[activityNode.GetString("action_id", string.Empty)];
            _skipActionDescription = _manager.References.SyncActions[activityNode.GetString("skip_action_id", string.Empty)];
            _currentAttemptsAmount = _manager.References.Amounts[activityNode.GetString("current_attempts_amount_id", string.Empty)].Amount;
            _maxAttemptsAmount = _manager.References.Amounts[activityNode.GetString("max_attempts_amount", string.Empty)].Amount;
            _startActivitySound = activityNode.GetString("start_activity_sound", string.Empty);
            _isTimerActive = _currentAttemptsAmount.Generate(_manager.Player, _args) <= 0.0;
            _endEventTs = _manager.References.Amounts[activityNode.GetString("timer_end_ts_amount_id", string.Empty)].Amount.Generate(_manager.Player, _args);
            ActivityHeader.text = LocalizationManager.GetTranslation(activityNode.GetString("activity_name_term", string.Empty), true);
            ActivityDescription.text = LocalizationManager.GetTranslation(activityNode.GetString("activity_descriptiption_term", string.Empty), true);
            CurrencyHeader.text = LocalizationManager.GetTranslation(activityNode.GetString("currency_name_term", string.Empty), true);
            CurrencyDescription.text = LocalizationManager.GetTranslation(activityNode.GetString("currency_description_term", string.Empty), true);
            CurrencyDescription.text = LocalizationManager.GetTranslation(activityNode.GetString("currency_description_term", string.Empty), true);
            _currencyRequired = activityNode.GetString("currency_required", string.Empty);
            UpdateStackIcon();
            UpdateCurrencyText();
            UpdateBottomText();
        }

        // PORTED_RVA: 0x4faa564
        private void UpdateBottomText()
        {
            if (_isTimerActive)
            {
                UpdateTimerText(_endEventTs - _manager.TsNow.Now);
            }
            else
            {
                UpdateAttemptText();
            }
        }

        // PORTED_RVA: 0x4faa090
        private void UpdateStackIcon()
        {
            CurrencyIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_stackId].Sprite);
            CurrencyIcon.SetNativeSize();
        }

        // PORTED_RVA: 0x4faa6f4
        private void UpdateAttemptText()
        {
            AttemptsText.text = string.Format(
                "{0} {1} / {2}",
                _attemptsText,
                _currentAttemptsAmount.Generate(_manager.Player, _args),
                _maxAttemptsAmount.Generate(_manager.Player, _args));
        }

        // PORTED_RVA: 0x4faa648
        private void UpdateTimerText(double seconds)
        {
            AttemptsText.text = _activityCooldownText + " " + TextHelper.ParsTimeFull(seconds);
        }

        // PORTED_RVA: 0x4faa14c
        private void UpdateCurrencyText()
        {
            int count = 0;
            foreach (IInventoryStack stack in _characterInventories.GetStacksById(_stackId))
            {
                count += stack.GetAmount();
            }

            CurrencyAmount.text = " " + count.ToString() + "/" + _currencyRequired;
        }

        // PORTED_RVA: 0x4faa8d4
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateCurrencyText();
            ConfirmButton.interactable = _startActionDescription.Check(_manager.Player);
        }

        // PORTED_RVA: 0x4faa9b4
        protected override void OnConfirmButtonClick()
        {
            if (!_startActionDescription.Check(_manager.Player, _args))
            {
                return;
            }

            if (_currentAttemptsAmount.Generate(_manager.Player, _args) > 0.0)
            {
                StartActivity();
            }
            else
            {
                ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
                dialog.SetText(
                    _confirmResetContentId,
                    _skipActionDescription.SyncPrice.GetAmount(_manager.Player).ToString(CultureInfo.InvariantCulture));
                dialog.AddOnConfirm(OnBuyDialogClose);
                dialog.Show();
            }

            base.OnConfirmButtonClick();
        }

        // PORTED_RVA: 0x4faad6c
        private void StartActivity()
        {
            _startActionDescription.Make(_manager.Player, _args);
            if (!string.IsNullOrEmpty(_ticketsSound))
            {
                _manager.SoundManager.PlaySound(_ticketsSound);
            }

            if (!string.IsNullOrEmpty(_startActivitySound))
            {
                _manager.SoundManager.PlaySound(_startActivitySound);
            }
        }

        // PORTED_RVA: 0x4faaea0
        private void OnBuyDialogClose(bool result)
        {
            if (!result)
            {
                return;
            }

            if (_skipActionDescription.Check(_manager.Player))
            {
                _commandModel.OnExecuted += OnCommandModelExecuted;
                _skipActionDescription.Make(_placeAnalitycs, _manager.Player);
                _manager.SoundManager.PlaySound("sounds_other_coin");
            }
            else if (!_skipActionDescription.CheckPrice(_manager.Player))
            {
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4fab27c
        private void OnCommandModelExecuted()
        {
            _commandModel.OnExecuted -= OnCommandModelExecuted;
            if (_startActionDescription.Check(_manager.Player, _args))
            {
                StartActivity();
            }
        }

        // PORTED_RVA: 0x4fab424
        protected override void OnHide()
        {
            Detach();
        }

        // PORTED_RVA: 0x4fab6a8
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4fab6b8
        private void OnSecondsRateTick()
        {
            if (!_isTimerActive)
            {
                return;
            }

            double remaining = _endEventTs - _manager.TsNow.Now;
            if (remaining <= 0.0)
            {
                _isTimerActive = false;
                UpdateAttemptText();
            }
            else
            {
                UpdateTimerText(remaining);
            }
        }

        // PORTED_RVA: 0x4fa9edc
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            _characterInventories.InventoryChanged += OnInventoryChanged;
            CancelButton.onClick.AddListener(OnBackgroundButtonClick);
        }

        // PORTED_RVA: 0x4fab440
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            _characterInventories.InventoryChanged -= OnInventoryChanged;
            _commandModel.OnExecuted -= OnCommandModelExecuted;
            CancelButton.onClick.RemoveListener(OnBackgroundButtonClick);
        }

        // PORTED_RVA: 0x4fab7b8
        public override void Dispose()
        {
            Detach();
            base.Dispose();
        }

        // PORTED_RVA: 0x4fab7d4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fab868
        public ActivitiesTicketsDialog()
        {
        }
    }
}
