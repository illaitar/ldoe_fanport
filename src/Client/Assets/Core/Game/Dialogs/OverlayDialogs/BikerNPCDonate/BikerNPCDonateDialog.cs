// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BikerNPCDonate.BikerNPCDonateDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.GlobalTimers;
using Assets.Core.Game.Shop.PriceInfo;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using I2.Loc;
using Models.Model.GlobalTimers;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BikerNPCDonate
{
    public class BikerNPCDonateDialog : ModalDialogController
    {
        [SerializeField]
        private BikerNPCDonateDialogContainer _container;

        private ISyncPriceAction _syncAction;
        private IActionDescription _action;
        private IServerCommandModel _commandModel;
        private IRequirementObserver _paymentIsSyncRequirementObserver;
        private IAmount _singlePaymentAmount;
        private IActionDescription _singlePaymentAction;
        private Arguments _arguments;
        private string _singlePaymentIconId;
        private double _singlePaymentAmountValue;
        private string _placeAnalytics;
        private IEither<Unit, (IRequirementObserver, TimerViewController)> _timer;

        // PORTED_RVA: 0x4fa4f84
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4fa4f8c
        protected override void OnInit()
        {
            base.OnInit();
            _commandModel = _manager.Player.ServerCommandModel;
        }

        // PORTED_RVA: 0x4fa4fc8
        protected override void OnShow()
        {
            base.OnShow();
            Attach();
        }

        // PORTED_RVA: 0x4fa5608
        private void OnActionClear()
        {
            UpdateButtonInteractable();
        }

        // PORTED_RVA: 0x4fa58bc
        private void OnActionAdded(IClientCommand command)
        {
            UpdateButtonInteractable();
        }

        // PORTED_RVA: 0x4fa58c0
        public void Setup(string contentView)
        {
            ContentView view = _manager.References.ContentViews[contentView];
            string npcNameTerm = view.ParamsNode.GetString("npc_name_term", string.Empty);
            string npcPhraseTerm = view.ParamsNode.GetString("npc_phrase_term", string.Empty);
            string npcActionName = view.ParamsNode.GetString("npc_action_name", string.Empty);
            IDictionary<string, object> paymentIsSyncNode = view.ParamsNode.TryGetNode("payment_is_sync", Consts.TrueRequirementNode);
            string syncActionId = view.ParamsNode.GetString("sync_action_id", string.Empty);
            string singlePaymentActionId = view.ParamsNode.GetString("single_action_id", string.Empty);
            string icon = view.ParamsNode.GetString("icon", string.Empty);
            string actionIcon = view.ParamsNode.GetString("action_icon", string.Empty);
            string buttonLabelTerm = view.ParamsNode.GetString("button_label_term", string.Empty);
            string globalTimerId = view.ParamsNode.GetString("global_timer_id", string.Empty);
            IDictionary<string, object> globalTimerReqNode = view.ParamsNode.TryGetNode("global_timer_requirement", Consts.FalseRequirementNode);
            _placeAnalytics = view.ParamsNode.GetString("place_analytics", "biker_donate");

            SetupPrices(paymentIsSyncNode, syncActionId, singlePaymentActionId);
            SetupTimer(globalTimerId, globalTimerReqNode);

            _container.NpcNameLabel.text = LocalizationManager.GetTermTranslation(npcNameTerm, true);
            _container.PhraseLabel.text = LocalizationManager.GetTermTranslation(npcPhraseTerm, true);
            _container.DescriptionLabel.text = LocalizationManager.GetTermTranslation(npcActionName, true);
            _container.Icon.sprite = _manager.LoadManager.GetSprite(icon);
            _container.ActionIcon.sprite = _manager.LoadManager.GetSprite(actionIcon);
            _container.ButtonLabel.text = LocalizationManager.GetTermTranslation(buttonLabelTerm, true);
            UpdateView();
        }

        // PORTED_RVA: 0x4fa5df0
        private void SetupPrices(IDictionary<string, object> paymentIsSyncRequirementNode, string syncActionId, string singlePaymentActionId)
        {
            IRequirement paymentIsSyncReq = FactoryManager.Factory.Build<IRequirement>(
                paymentIsSyncRequirementNode.GetString("type", string.Empty),
                paymentIsSyncRequirementNode);
            _paymentIsSyncRequirementObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                paymentIsSyncReq.Type,
                _manager.Player,
                paymentIsSyncReq);
            _syncAction = _manager.References.SyncActions[syncActionId];
            _singlePaymentAction = _manager.References.Actions[singlePaymentActionId];
            _arguments = new Arguments();
            _arguments.AddEntity("player", _manager.Player);
            _arguments.AddEntity("location", _manager.LocationsManager.Current);
            IPriceInfo singlePriceInfo = FactoryManager.Factory.Build<IPriceInfo>(
                _singlePaymentAction.Price.Type,
                _manager,
                _singlePaymentAction.Price);
            _singlePaymentIconId = singlePriceInfo.SpriteId;
            _singlePaymentAmountValue = singlePriceInfo.Amount;
        }

        // PORTED_RVA: 0x4fa6520
        private void SetupTimer(string globalTimerId, IDictionary<string, object> globalTimerRequirementNode)
        {
            if (string.IsNullOrEmpty(globalTimerId))
            {
                _timer = new Left<Unit, (IRequirementObserver, TimerViewController)>(Unit.unit);
                return;
            }

            IRequirement timerReq = FactoryManager.Factory.Build<IRequirement>(
                globalTimerRequirementNode.GetString("type", string.Empty),
                globalTimerRequirementNode);
            IRequirementObserver timerReqObserver = FactoryManager.Factory.Build<IRequirementObserver>(
                timerReq.Type,
                _manager.Player,
                timerReq);
            IGlobalTimer globalTimer = _manager.EntityContext.GlobalTimersModelView.GlobalTimers[globalTimerId];
            TimerViewController timerViewController = new TimerViewController(
                _manager,
                new global::Assets.Core.UI.Common.TimerView.Timers.GlobalTimer(globalTimer),
                _container.TimerView,
                new SimpleTimerViewFormatter());
            if (timerReqObserver.Check())
            {
                timerViewController.Activate();
            }

            _timer = new Right<Unit, (IRequirementObserver, TimerViewController)>((timerReqObserver, timerViewController));
        }

        // PORTED_RVA: 0x4fa6ad8
        private void OnPayClick()
        {
            if (_paymentIsSyncRequirementObserver.Check())
            {
                ProcessSyncPayment();
            }
            else
            {
                ProcessSinglePayment();
            }
        }

        // PORTED_RVA: 0x4fa6b98
        private void ProcessSyncPayment()
        {
            if (_syncAction.Check(_manager.Player))
            {
                _syncAction.Make(_placeAnalytics, _manager.Player);
                _manager.SoundManager.PlaySound("sounds_other_coin");
                UpdateButtonInteractable();
            }
            else if (!_syncAction.CheckPrice(_manager.Player))
            {
                Hide();
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            }
        }

        // PORTED_RVA: 0x4fa6edc
        private void ProcessSinglePayment()
        {
            if (_singlePaymentAction.Check(_manager.Player, _arguments))
            {
                _singlePaymentAction.Make(_manager.Player, _arguments);
                Hide();
            }
        }

        // PORTED_RVA: 0x4fa6ab8
        private void UpdateView()
        {
            UpdateButton();
            UpdateButtonInteractable();
            UpdateTimer();
        }

        // PORTED_RVA: 0x4fa704c
        private void UpdateButton()
        {
            bool isSync = _paymentIsSyncRequirementObserver.Check();
            int amount = isSync
                ? (int)_syncAction.SyncPrice.GetAmount(_manager.Player)
                : (int)_singlePaymentAmountValue;
            if (amount <= 0)
            {
                _container.PriceGO.SetActive(false);
                return;
            }

            _container.PriceGO.SetActive(true);
            _container.PriceAmount.text = amount.ToString();
            _container.PriceIcon.sprite = _manager.LoadManager.GetSprite(isSync ? "UI/Icon_Coin" : _singlePaymentIconId);
        }

        // PORTED_RVA: 0x4fa560c
        private void UpdateButtonInteractable()
        {
            bool interactable;
            if (_paymentIsSyncRequirementObserver.Check())
            {
                interactable = _commandModel.IsEmpty && _syncAction != null && _syncAction.CheckRequirement(_manager.Player);
            }
            else
            {
                interactable = _singlePaymentAction != null && _singlePaymentAction.Check(_manager.Player, _arguments);
            }

            _container.PayButton.interactable = interactable;
        }

        // PORTED_RVA: 0x4fa7314
        private void UpdateTimer()
        {
            if (_timer.IsLeft)
            {
                return;
            }

            if (_timer.AsRight.Item1.Check())
            {
                _timer.AsRight.Item2.Activate();
            }
            else
            {
                _timer.AsRight.Item2.Deactivate();
            }
        }

        // PORTED_RVA: 0x4fa4fe4
        private void Attach()
        {
            _container.PayButton.onClick.AddListener(OnPayClick);
            _commandModel.OnExecuted += OnExecuted;
            _commandModel.OnActionAdded += OnActionAdded;
            _commandModel.OnActionClear += OnActionClear;
            _paymentIsSyncRequirementObserver.Attach();
            _paymentIsSyncRequirementObserver.Changed += OnIsSyncRequirementChanged;
            if (_timer.IsRight)
            {
                _timer.AsRight.Item1.Attach();
                _timer.AsRight.Item1.Changed += OnTimerRequirementChanged;
            }
        }

        // PORTED_RVA: 0x4fa7594
        private void OnIsSyncRequirementChanged(IRequirementObserver observer)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4fa7598
        private void OnTimerRequirementChanged(IRequirementObserver observer)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4fa759c
        private void OnExecuted()
        {
            Hide();
        }

        // PORTED_RVA: 0x4fa75a4
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
        }

        // PORTED_RVA: 0x4fa75c0
        private void Detach()
        {
            _container.PayButton.onClick.RemoveListener(OnPayClick);
            _commandModel.OnExecuted -= OnExecuted;
            _commandModel.OnActionAdded -= OnActionAdded;
            _commandModel.OnActionClear -= OnActionClear;
            _paymentIsSyncRequirementObserver.Detach();
            _paymentIsSyncRequirementObserver.Changed -= OnIsSyncRequirementChanged;
            if (_timer.IsRight)
            {
                _timer.AsRight.Item1.Detach();
                _timer.AsRight.Item1.Changed -= OnTimerRequirementChanged;
                _timer.AsRight.Item2.Deactivate();
            }
        }

        // PORTED_RVA: 0x4fa7c5c
        public override void Dispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4fa7c60
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fa7cf4
        public BikerNPCDonateDialog()
        {
        }
    }
}
