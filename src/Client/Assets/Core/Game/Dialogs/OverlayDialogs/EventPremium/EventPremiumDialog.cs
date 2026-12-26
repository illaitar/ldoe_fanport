// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.EventPremiumDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Descriptions;
using Assets.Core.Game.Shop.Controllers.ShopPacks.Dialogs;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Models.Dialogs;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium
{
    public sealed class EventPremiumDialog : ShopPackDialogController
    {
        private EventPremiumDialogContainer _eventPremiumContainer;
        private EventPremiumCardController _silverCardController;
        private EventPremiumCardController _goldCardController;

        // PORTED_RVA: 0x4f90374
        protected override void OnInit()
        {
            base.OnInit();
            _eventPremiumContainer = (EventPremiumDialogContainer)_container;
        }

        // PORTED_RVA: 0x4f90404
        protected override void InitContent()
        {
            base.InitContent();
            OverlayDialogDescription dialogDescr = _manager.References.OverlayDialogs[Id];
            EventPremiumDialogDescription description = new EventPremiumDialogDescription(Id, dialogDescr.Params);
            string premiumCardRewardsGroupId = GetParam("premium_card_rewards_group_id", string.Empty);
            string titleTerm = GetParam("custom_dialog_title", string.Empty);
            if (string.IsNullOrEmpty(titleTerm))
            {
                titleTerm = description.TitleTerm;
            }

            _eventPremiumContainer.SetTitle(titleTerm, description.DescriptionTerm);
            CardsVisibilityState cardsVisibilityState = description.GetCardsVisibilityState();
            _eventPremiumContainer.SetCardsVisibilityState(cardsVisibilityState);

            CompositePayment compositePayment = (CompositePayment)_payment;
            (IPayment silverPayment, IPayment goldPayment) = cardsVisibilityState switch
            {
                CardsVisibilityState.OnlySilver => (compositePayment.Payments[0], (IPayment)null),
                CardsVisibilityState.OnlyGold => ((IPayment)null, compositePayment.Payments[0]),
                CardsVisibilityState.Both => (compositePayment.Payments[0], compositePayment.Payments[1]),
                _ => throw new ArgumentOutOfRangeException()
            };

            if (silverPayment != null)
            {
                _silverCardController = new EventPremiumCardController(_manager, _eventPremiumContainer.SilverCard, description.SilverCard, silverPayment, _shopPackViewDescription, premiumCardRewardsGroupId);
                _silverCardController.Activate();
            }

            if (goldPayment != null)
            {
                _goldCardController = new EventPremiumCardController(_manager, _eventPremiumContainer.GoldCard, description.GoldCard, goldPayment, _shopPackViewDescription, premiumCardRewardsGroupId);
                _goldCardController.Activate();
            }

            Attach();
        }

        // PORTED_RVA: 0x4f90e90
        protected override void OnShow()
        {
            base.OnShow();
            _eventPremiumContainer.StartDialogShowingAnimation();
        }

        // PORTED_RVA: 0x4f90ef0
        protected override void OnHide()
        {
            base.OnHide();
            _eventPremiumContainer.StartDialogHidingAnimation();
        }

        // PORTED_RVA: 0x4f90f50
        protected override void OnUpdate()
        {
            base.OnUpdate();
            _silverCardController?.Update();
            _goldCardController?.Update();
        }

        // PORTED_RVA: 0x4f90fa0
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f90dd4
        private void Attach()
        {
            if (_silverCardController != null)
            {
                _silverCardController.PaymentComplete += OnComplete;
            }

            if (_goldCardController != null)
            {
                _goldCardController.PaymentComplete += OnComplete;
            }
        }

        // PORTED_RVA: 0x4f90fa8
        private void Detach()
        {
            if (_silverCardController != null)
            {
                _silverCardController.PaymentComplete -= OnComplete;
            }

            if (_goldCardController != null)
            {
                _goldCardController.PaymentComplete -= OnComplete;
            }
        }

        // PORTED_RVA: 0x4f91064
        protected override void OnDispose()
        {
            Detach();
            _silverCardController?.Deactivate();
            _goldCardController?.Deactivate();
        }

        // PORTED_RVA: 0x4f910a0
        public EventPremiumDialog()
        {
        }
    }
}
