// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcExchangeCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Resources;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcExchangeCellController : ControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler, IPointerClickHandler
    {
        public EventNpcExchangeCellContainer Container;
        private GameManager _manager;
        private EventNpcReputationExchangeCellViewDescription _viewDescription;
        private LimitedResource _resource;
        private IRequirement _requirement;
        private ISyncPriceAction _buyPriceAction;

        // PORTED_RVA: 0x50daa10
        public void Init(GameManager manager, EventNpcReputationExchangeCellViewDescription cellViewDescription)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _viewDescription = cellViewDescription;
            _resource = _manager.LocationsManager.Current.LocationModel.Resources.Get<LimitedResource>(_viewDescription.LimitId);
            _requirement = _manager.References.Requirements[_viewDescription.AvailabilityRequirementId].Requirement;
            _buyPriceAction = string.IsNullOrEmpty(_viewDescription.BuyPriceActionId)
                ? null
                : _manager.References.SyncActions[_viewDescription.BuyPriceActionId];
            Container.Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[_viewDescription.StackId].Sprite);
            Container.Icon.SetNativeSize();
            UpdateView(true);
            _resource.AmountChanged += OnAmountChanged;
            CallInited();
        }

        // PORTED_RVA: 0x50daf90
        private void OnAmountChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x50dadd0
        private void UpdateView(bool immediately = false)
        {
            int current = (int)_resource.GetAmount();
            int maxInt = (int)_resource.Maximum;
            float maxFloat = _resource.Maximum;
            Container.Bar.StopAndReset();
            Container.Bar.From = immediately ? current / maxFloat : Container.Bar.To;
            Container.Bar.To = current / maxFloat;
            if (maxInt == current)
            {
                Container.Bar.AddOnFinish(_ =>
                {
                    Container.Icon.SetAlpha(0.4f);
                    Container.BlockIcon.enabled = true;
                });
            }
            else
            {
                Container.BlockIcon.enabled = false;
                Container.Icon.SetAlpha(1f);
            }
            Container.Bar.Play(immediately);
        }

        // PORTED_RVA: 0x50daf98
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                _viewDescription.StackId,
                Container.CellTransform.position,
                Vector3.up * Container.CellTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x50db0bc
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50db0e8
        public void OnPointerClick(PointerEventData eventData)
        {
            IArguments args = new Arguments();
            args.AddEntity("location", GameManager.Instance.LocationsManager.Current.LocationModel);
            if (!_viewDescription.IsBuyable || !_requirement.Check(_manager.Player, args))
            {
                return;
            }
            if (!_manager.Player.ServerCommandModel.IsEmpty)
            {
                return;
            }
            ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
            IArguments priceArgs = new Arguments();
            priceArgs.AddEntity("player", _manager.Player);
            double amount = _buyPriceAction.SyncPrice.GetAmount(_manager.Player, priceArgs);
            dialog.SetText(_viewDescription.ConfirmPaymentDialogContentViewId, amount.ToString());
            dialog.SetResource(_buyPriceAction.SyncPrice.ResourceId);
            dialog.AddOnConfirm(OnBuyPremiumCargoDialogClose);
            dialog.Show();
        }

        // PORTED_RVA: 0x50db628
        private void OnBuyPremiumCargoDialogClose(bool result)
        {
            if (!result || _buyPriceAction == null)
            {
                return;
            }
            if (_buyPriceAction.CheckRequirement(_manager.Player) && _buyPriceAction.CheckPrice(_manager.Player))
            {
                _buyPriceAction.Make("shop", _manager.Player);
                BuyBoxAttachCallbacks();
            }
            else
            {
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object> { { "category", "money" } });
            }
        }

        // PORTED_RVA: 0x50db914
        private void BuyBoxAttachCallbacks()
        {
            _manager.Player.ServerCommandModel.OnExecuted += OnBuyBoxCommandSuccess;
            _manager.Player.ServerCommandModel.OnFailExecuted += OnBuyBoxCommandFail;
        }

        // PORTED_RVA: 0x50dbac8
        private void BuyBoxDetachCallbacks()
        {
            _manager.Player.ServerCommandModel.OnExecuted -= OnBuyBoxCommandSuccess;
            _manager.Player.ServerCommandModel.OnFailExecuted -= OnBuyBoxCommandFail;
        }

        // PORTED_RVA: 0x50dbc7c
        private void OnBuyBoxCommandSuccess()
        {
            BuyBoxDetachCallbacks();
        }

        // PORTED_RVA: 0x50dbc80
        private void OnBuyBoxCommandFail()
        {
            BuyBoxDetachCallbacks();
        }

        // PORTED_RVA: 0x50dbc84
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            if (_resource != null)
            {
                _resource.AmountChanged -= OnAmountChanged;
            }
            Container.Bar.Stop();
            BuyBoxDetachCallbacks();
        }

        // PORTED_RVA: 0x50dbd60
        public EventNpcExchangeCellController()
        {
        }
    }
}
