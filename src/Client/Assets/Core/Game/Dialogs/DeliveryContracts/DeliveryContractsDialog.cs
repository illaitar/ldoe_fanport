using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions;
using Assets.Core.Game.Dialogs.DeliveryContracts.States;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Resources;
using Utils;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractsDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public DeliveryContractsDialogContainer Container;
        private IResource _priceResource;
        private DeliveryContractsViewModel _viewModel;
        private DeliveryViewDescription _viewDescription;
        private DeliveryContractsScrollController _scrollController;
        private DeliveryContractsPreparingController _preparingController;
        private DeliveryContractsProcessController _processController;
        private DeliveryContractsDialogStateBase _currentState;
        private Dictionary<DeliveryContractsState, DeliveryContractsDialogStateBase> _dialogStates;

        // PORTED_RVA: 0x51fcde8
        public override string DialogId => "delivery_contracts";

        // PORTED_RVA: 0x51fce28
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x51fce40
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x51fce44
        protected override void OnShow()
        {
            string deliveryId = GetParam<string>("delivery_id", string.Empty);
            _viewDescription = Manager.References.DeliveryContractsView.Deliveries[deliveryId];
            _viewModel = new DeliveryContractsViewModel(Manager, _viewDescription);
            _dialogStates = new Dictionary<DeliveryContractsState, DeliveryContractsDialogStateBase>
            {
                {
                    DeliveryContractsState.Selection,
                    new DeliveryContractsScrollController(Manager, Container, _viewDescription, _viewModel)
                },
                {
                    DeliveryContractsState.Prepare,
                    new DeliveryContractsPreparingController(Manager, Container, _viewDescription, _viewModel)
                },
                {
                    DeliveryContractsState.Delivery,
                    new DeliveryContractsProcessController(Manager, Container, _viewDescription, _viewModel)
                }
            };
            Container.MoneyVisibilityState.State = Manager.References.Requirements[_viewDescription.SeasonRequirementId].Requirement.Check(Manager.Player) ? 1 : 0;
            Container.Root.SetActive(true);
            _viewModel.CheckAndReset();
            foreach (DeliveryContractsDialogStateBase state in _dialogStates.Values)
            {
                state.Init();
            }
            OnStateChanged(_viewModel.State);
            OnSecondsRateTick();
            SetCurrencyView();
            SetInsuranceCurrencyView();
            Manager.SoundManager.PlaySound("audio_sounds_interface_open_window");
            if (!string.IsNullOrEmpty(_viewDescription.AnalyticsDialogShowLabel))
            {
                Manager.AnalyticsManager.CustomTrack(true, true, _viewModel.ViewDescription.AnalyticsCategory, "window_open", _viewDescription.AnalyticsDialogShowLabel, 1, "");
            }
            Attach();
        }

        // PORTED_RVA: 0x51fe808
        protected override void OnHide()
        {
            StopAllCoroutines();
            Manager.ModelView.TooltipModelView.HideTooltip();
            Container.Root.SetActive(false);
            InnerDispose();
        }

        // PORTED_RVA: 0x51fe578
        private void DrawCurrency()
        {
            SetCurrencyView();
            SetInsuranceCurrencyView();
        }

        // PORTED_RVA: 0x51fea14
        private void SetCurrencyView()
        {
            if (string.IsNullOrEmpty(_viewDescription.PriceResourceId))
            {
                Container.MoneyVisibilityState.State = 0;
            }
            else
            {
                _priceResource = Manager.Player.Resources[_viewDescription.PriceResourceId];
                PlayCounter(Container.CurrencyCounter, (float)_priceResource.GetAmount(), true);
                Container.CurrencyIcon.sprite = Manager.LoadManager.GetSprite(Manager.References.ResourceViewDescriptions[_viewDescription.PriceResourceId].IconSmall);
                Container.MoneyVisibilityState.State = 1;
            }
        }

        // PORTED_RVA: 0x51fec5c
        private void SetInsuranceCurrencyView()
        {
            Container.InsuranceCurrencyIcon.gameObject.SetActive(!_viewModel.GetInsuranceAction().SyncPrice.CheckPriceIsFree(Manager.Player));
            Container.InsuranceCurrencyIcon.sprite = Manager.LoadManager.GetSprite(_viewDescription.InsuranceCurrencyIcon);
        }

        // PORTED_RVA: 0x51fef0c
        private void OnPriceResourceAmountChanged(IResource resource, double oldValue, double newValue)
        {
            PlayCounter(Container.CurrencyCounter, (float)newValue);
        }

        // PORTED_RVA: 0x51fedb0
        private static void PlayCounter(CounterAnimation counter, float value, bool immediately = false)
        {
            counter.Stop();
            counter.From = counter.CurrentValue;
            counter.To = value;
            counter.Play(immediately);
        }

        // PORTED_RVA: 0x51fe4d8
        private void OnSecondsRateTick()
        {
            _viewModel.CheckAndReset();
            Container.TimeLabel.text = TextHelper.ParsTimeWithoutSeconds(_viewModel.GetRemainingTimeToDeliveryReset());
        }

        // PORTED_RVA: 0x51fe3c8
        private void OnStateChanged(DeliveryContractsState state)
        {
            Container.DialogState.State = (int)state;
            _currentState?.Deactivate();
            _currentState = _dialogStates[state];
            _currentState.Activate();
            SetCurrencyView();
            SetInsuranceCurrencyView();
        }

        // PORTED_RVA: 0x51ff080
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x51ff088
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x51ff090
        private void TutorialButtonClick()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", new Dictionary<string, object>
            {
                { "content_view", _viewDescription.TutorialId },
                { "analytics_category", _viewModel.ViewDescription.AnalyticsCategory }
            }));
        }

        // PORTED_RVA: 0x51fe590
        private void Attach()
        {
            _viewModel.StateChanged += OnStateChanged;
            if (_priceResource != null)
            {
                _priceResource.AmountChanged += OnPriceResourceAmountChanged;
            }
            Manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
            Container.CloseButton.onClick.AddListener(CloseDialog);
            Container.TutorialButton.onClick.AddListener(TutorialButtonClick);
        }

        // PORTED_RVA: 0x51ff21c
        private void Detach()
        {
            _viewModel.StateChanged -= OnStateChanged;
            if (_priceResource != null)
            {
                _priceResource.AmountChanged -= OnPriceResourceAmountChanged;
            }
            Manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
            Container.CloseButton.onClick.RemoveListener(CloseDialog);
            Container.TutorialButton.onClick.RemoveListener(TutorialButtonClick);
        }

        // PORTED_RVA: 0x51fe864
        private void InnerDispose()
        {
            Detach();
            _currentState?.Deactivate();
            foreach (DeliveryContractsDialogStateBase state in _dialogStates.Values)
            {
                state.Dispose();
            }
            Container.CurrencyCounter.Stop();
        }

        // PORTED_RVA: 0x51ff4a4
        protected override void OnDispose()
        {
            StopAllCoroutines();
            InnerDispose();
        }

        // PORTED_RVA: 0x51ff4c0
        public DeliveryContractsDialog()
        {
        }
    }
}
