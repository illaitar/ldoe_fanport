// PORTED_CLASS: Assets.Core.Game.Dialogs.Rates.RatesDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Rates.Descriptions;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.EventSystems;
using Utils;

namespace Assets.Core.Game.Dialogs.Rates
{
    public class RatesDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public RatesDialogContainer Container;
        private double _time;
        private bool _timerActive;
        private IAmount _amount;
        private Arguments _arguments;
        private IAmount _timerAmount;
        private IActionDescription _action;
        private ISyncPriceAction _priceAction;
        private IServerCommandModel _commandModel;
        private RatesViewDescription _viewDescription;
        private readonly Selection<RatesItemViewDescription> _selection = new Selection<RatesItemViewDescription>();

        // PORTED_RVA: 0x4ea3630
        public override string DialogId => "rates_dialog";

        // PORTED_RVA: 0x4ea3670
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ea3688
        protected override void OnInit()
        {
            _commandModel = Manager.Player.ServerCommandModel;
            Container.CloseButton.onClick.AddListener(OnNativeReturn);
            Container.BetButton.onClick.AddListener(OnBetClick);
        }

        // PORTED_RVA: 0x4ea37a8
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _arguments = new Arguments();
            _arguments.AddEntity("location", Manager.LocationsManager.Current);
            _viewDescription = new RatesViewDescription(DialogDescription.Params);
            _action = Manager.References.Actions[_viewDescription.ActionId];
            _priceAction = Manager.References.SyncActions[_viewDescription.PriceActionId];
            _timerAmount = Manager.References.Amounts[_viewDescription.TimeAmountId].Amount;
            _amount = Manager.References.Amounts[_viewDescription.AmountId].Amount;
            Container.Price.text = _amount.Generate(Player).ToString(CultureInfo.InvariantCulture);
            Container.TimerLabel.text = LocalizationManager.GetTermTranslation(_viewDescription.TimerLabel, true);
            InventoryStackView stackView = Manager.References.InventoryStackViews[_viewDescription.StackId];
            for (int i = 0; i < Container.StackIcons.Length; i++)
            {
                Container.StackIcons[i].sprite = Manager.LoadManager.GetSprite(stackView.Sprite);
            }

            for (int i = 0; i < _viewDescription.Items.Count; i++)
            {
                Container.Items[i].Init(Manager, _selection, _viewDescription.Items[i]);
            }

            UpdateStacksCount();
            Container.BetButton.interactable = _action.Price.Check(Player);
            _timerActive = !_action.Requirement.Check(Player);
            _time = _timerAmount.Generate(Player);
            Container.BalanceGo.SetSafeActive(!_timerActive);
            Container.TimerGo.SetSafeActive(_timerActive);
            if (_timerActive && _time > 0.0)
            {
                Container.Timer.text = TextHelper.ParsTimeFull(_time);
            }

            Attach();
            _selection.Item = _viewDescription.Items.FirstOrDefault();
        }

        // PORTED_RVA: 0x4ea4774
        protected override void OnHide()
        {
            Container.Root.SetActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x4ea4560
        private void UpdateStacksCount()
        {
            Container.Amount.text = Player.Character.Inventories.GetStackAmount(_viewDescription.StackId).ToString();
        }

        // PORTED_RVA: 0x4ea481c
        private void OnSelected(
            Selection<RatesItemViewDescription> self,
            RatesItemViewDescription oldItem,
            RatesItemViewDescription newItem)
        {
            Container.Rate.text = newItem.BetRate;
            Container.Name.text = string.Concat(
                LocalizationManager.GetTermTranslation(_viewDescription.NamePrefix, true),
                " ",
                LocalizationManager.GetTermTranslation(newItem.Name, true));
            IAmount itemAmount = Manager.References.Amounts[newItem.AmountId].Amount;
            double value = _amount.Generate(Player) * itemAmount.Generate(Player);
            Container.Reward.text = value.ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x4ea4b68
        private void OnBetClick()
        {
            Container.BetButton.interactable = false;
            if (TryAction())
            {
                return;
            }

            ConfirmDonateDialog dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            double price = _priceAction.SyncPrice.GetAmount(Player);
            dialog.SetText(_viewDescription.ResetTimerDialogId, price.ToString(CultureInfo.InvariantCulture));
            dialog.AddOnConfirm(OnBuyDialogClose);
            dialog.Show();
        }

        // PORTED_RVA: 0x4ea4dec
        private bool TryAction()
        {
            if (!_action.Check(Player, _arguments))
            {
                return false;
            }

            _action.Make(Player, _arguments);
            if (!string.IsNullOrEmpty(_viewDescription.TicketsSound))
            {
                Manager.SoundManager.PlaySound(_viewDescription.TicketsSound);
            }

            DialogsController.HideDialog();
            return true;
        }

        // PORTED_RVA: 0x4ea4f98
        private void SecondsRateOnOnTick()
        {
            if (!_timerActive)
            {
                return;
            }

            if (_time <= 0.0)
            {
                _timerActive = false;
                Container.BalanceGo.SetSafeActive(true);
                Container.TimerGo.SetSafeActive(false);
            }

            Container.Timer.text = TextHelper.ParsTimeFull(_time--);
        }

        // PORTED_RVA: 0x4ea5084
        private void OnBuyDialogClose(bool result)
        {
            if (!result)
            {
                Container.BetButton.interactable = true;
                return;
            }

            if (_priceAction.Check(Player))
            {
                _commandModel.OnExecuted += OnCommandModelExecuted;
                _priceAction.Make("rates", Player);
                Manager.SoundManager.PlaySound("sounds_other_coin");
            }
            else if (!_priceAction.CheckPrice(Player))
            {
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                Manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            }
        }

        // PORTED_RVA: 0x4ea545c
        private void OnCommandModelExecuted()
        {
            _commandModel.OnExecuted -= OnCommandModelExecuted;
            if (!TryAction())
            {
                Container.BetButton.interactable = true;
            }
        }

        // PORTED_RVA: 0x4ea5588
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ea55a0
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ea4f80
        protected new void CloseDialog()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4ea4664
        private void Attach()
        {
            _selection.Selected += OnSelected;
            Manager.ModelView.SecondsRate.OnTick += SecondsRateOnOnTick;
        }

        // PORTED_RVA: 0x4ea55b8
        private void Detach()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }

            _commandModel.OnExecuted -= OnCommandModelExecuted;
            Manager.ModelView.SecondsRate.OnTick -= SecondsRateOnOnTick;
        }

        // PORTED_RVA: 0x4ea47a8
        private void InnerDispose()
        {
            Detach();
            for (int i = 0; i < Container.Items.Length; i++)
            {
                Container.Items[i].Dispose();
            }
        }

        // PORTED_RVA: 0x4ea577c
        protected override void OnDispose()
        {
            StopAllCoroutines();
            Container.CloseButton.onClick.RemoveListener(OnNativeReturn);
            Container.BetButton.onClick.RemoveListener(OnBetClick);
            InnerDispose();
        }

        // PORTED_RVA: 0x4ea5888
        public RatesDialog()
        {
        }
    }
}
