// PORTED_CLASS: Assets.Core.Game.Dialogs.Rituals.CommuneRitualsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.EventCalendar.Events.BossCalendarPanel;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementContainer;
using Assets.Core.Models.Resources;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.UI.Common.TimerView;
using Assets.Core.UI.Common.TimerView.Formatters;
using Assets.Core.UI.Common.TimerView.Timers;
using Extensions;
using I2.Loc;
using LdoeClient.Utils;
using UnityEngine;
using ITimer = Assets.Core.Any.ITimer;

namespace Assets.Core.Game.Dialogs.Rituals
{
    public class CommuneRitualsDialog : DialogController
    {
        public CommuneRitualsDialogContainer Container;
        private readonly Selection<CommuneRitualsCardController> _selected = new Selection<CommuneRitualsCardController>();
        private CommuneRitualsDescription _description;
        private CommuneRitualsModel _model;
        private ITimer _timer;
        private ResourceViewController _currencyViewController;
        private TimerViewController _timerViewController;
        private PriceButtonController _startButtonController;
        private IList<CommuneRitualsCardController> _cardControllers;

        // PORTED_RVA: 0x4ea0508
        public override string DialogId => "commune_rituals";

        // PORTED_RVA: 0x4ea0548
        protected override void OnInit()
        {
            _description = new CommuneRitualsDescription(DialogDescription.Params);
            _model = new CommuneRitualsModel(Manager, _description);
            _timer = Manager.TimersSystem.BuildTimer(1.0, UpdateTimer, true);

            IResource currencyResource = Manager.Player.Get<IResourceCollection>("resources")[_description.CurrencyResourceId];
            _currencyViewController = new ResourceViewController(
                Manager,
                Container.CurrencyView,
                new SimpleResourceViewFormatter(),
                currencyResource.AsResourceProvider());

            _timerViewController = new TimerViewController(
                Manager,
                new AmountTimer(Manager.Player, new SimpleAmount(_model.EndTs)),
                Container.TimerView,
                new ConcatenativeTimerViewFormatter(_description.TimerTerm, new SimpleTimerViewFormatter()),
                null,
                true);

            _startButtonController = new PriceButtonController(
                Manager,
                Container.StartButtonContainer,
                (_description.StartPriceActionId, true));

            _currencyViewController.Activate();
            _timerViewController.Activate();
            _startButtonController.Activate();
            _startButtonController.SetInteractable(false);

            _cardControllers = new List<CommuneRitualsCardController>();
            ISyncPrice startPrice = Manager.References.SyncActions[_description.StartPriceActionId].SyncPrice;
            for (int i = 0; i < _description.Cards.Count && i < Container.CardContainers.Length; i++)
            {
                CommuneRitualsCardController cardController = new CommuneRitualsCardController(
                    Manager,
                    _description.Cards[i],
                    Container.CardContainers[i],
                    _selected,
                    startPrice,
                    i);
                cardController.Activate();
                _cardControllers.Add(cardController);
            }

            _model.Changed += OnModelChanged;
            _selected.Selected += OnCardSelect;
            _startButtonController.SucceedClick += OnStart;
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.CurrencyController.Init(Manager, "coins", "money", string.Empty);
            UpdateStartResourceView();
        }

        // PORTED_RVA: 0x4ea1314
        private void UpdateStartResourceView()
        {
            if (Manager.Player.Get<IResourceCollection>("resources")[_description.StartPriceResource] is LimitedResource limitedResource)
            {
                double amount = limitedResource.GetAmount();
                float maximum = limitedResource.Maximum;
                Container.ResourceAmountLabel.text = string.Format("{0}/{1}", maximum - amount, maximum);
                Container.ResourceState.State = amount >= maximum ? 1 : 0;
            }
        }

        // PORTED_RVA: 0x4ea1524
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ea153c
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            _startButtonController.UpdateView();
            UpdateCards();
        }

        // PORTED_RVA: 0x4ea18dc
        private void OnCardSelect(Selection<CommuneRitualsCardController> self, CommuneRitualsCardController oldItem, CommuneRitualsCardController newItem)
        {
            _startButtonController.SetInteractable(_selected.Item != null);
        }

        // PORTED_RVA: 0x4ea1938
        private void OnStart()
        {
            _selected.Item.StartRitual();
            CloseDialog();
        }

        // PORTED_RVA: 0x4ea1990
        private void OnModelChanged()
        {
            UpdateStartResourceView();
            UpdateTimerView();
            UpdateCards();
        }

        // PORTED_RVA: 0x4ea19b0
        private void UpdateTimerView()
        {
            _timerViewController.SetTimer(new AmountTimer(Manager.Player, new SimpleAmount(_model.EndTs)));
        }

        // PORTED_RVA: 0x4ea1a80
        private void UpdateTimer(ITimer _)
        {
            if (CheckActiveRequirement())
            {
                _model.UpdateTimer();
                return;
            }

            _startButtonController.SetAvailable(false);
            _timerViewController.SetHardTimeText(LocalizationManager.GetTermTranslation(_description.TimerEndedTerm, true));
            _timerViewController.Detach();
        }

        // PORTED_RVA: 0x4ea1b6c
        private bool CheckActiveRequirement()
        {
            string activeRequirement = DialogDescription.Params.GetString("active_requirement", string.Empty);
            if (!string.IsNullOrEmpty(activeRequirement) && Manager.References.Requirements.TryGetValue(activeRequirement, out IRequirementContainer requirementContainer))
            {
                return requirementContainer.Requirement.Check(Manager.Player, Manager.EntityContext.Arguments);
            }

            return true;
        }

        // PORTED_RVA: 0x4ea1580
        private void UpdateCards()
        {
            IList<string> rituals = _model.Rituals;
            for (int i = 0; i < _cardControllers.Count && i < rituals.Count; i++)
            {
                _cardControllers[i].SetRitual(_description.Cards[i].RitualsDescriptions[rituals[i]]);
            }
        }

        // PORTED_RVA: 0x4ea1e48
        protected override void OnHide()
        {
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4ea1e70
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4ea1e78
        protected override void OnDispose()
        {
            _timer.Stop();
            _currencyViewController.Deactivate();
            _timerViewController.Deactivate();
            _startButtonController.Deactivate();
            foreach (CommuneRitualsCardController cardController in _cardControllers)
            {
                cardController.Deactivate();
            }

            _model.Changed -= OnModelChanged;
            _selected.Selected -= OnCardSelect;
            _startButtonController.SucceedClick -= OnStart;
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.CurrencyController.Dispose();
        }

        // PORTED_RVA: 0x4ea2410
        public CommuneRitualsDialog()
        {
        }
    }
}
