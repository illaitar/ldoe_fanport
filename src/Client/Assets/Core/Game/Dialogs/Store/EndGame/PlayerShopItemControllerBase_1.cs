// PORTED_CLASS: Assets.Core.Game.Dialogs.Store.EndGame.PlayerShopItemControllerBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.Store.EndGame
{
    public abstract class PlayerShopItemControllerBase<TContainer> : ShowHideBaseCoreController
        where TContainer : PlayerShopItemContainerBase
    {
        protected readonly GameManager _manager;
        protected readonly EndGameShopItem _model;
        protected readonly TContainer _container;
        protected IPayment _payment;
        protected SingleRewardInfo _rewardInfo;

        protected abstract void OnDraw();
        protected abstract void OnRedraw();
        protected abstract void OnButtonClicked();

        // PORTED_RVA: 0x76f9b38
        protected PlayerShopItemControllerBase(GameManager manager, EndGameShopItem model, TContainer container)
        {
            _manager = manager;
            _model = model;
            _container = container;
        }

        // PORTED_RVA: 0x76f9b98
        protected override void OnActivate()
        {
            InitPayment(_model.GetPaymentDescription());
            _rewardInfo = _payment.GetRewardInfo().GetInfo().FirstOrDefault();
            _container.SetActive(true);
            Attach();
        }

        // PORTED_RVA: 0x76f9cc8
        private void InitPayment(PaymentDescription paymentDescription)
        {
            _payment = FactoryManager.Factory.Build<IPayment>(paymentDescription.Type, _manager, paymentDescription);
            _payment.Init();
        }

        // PORTED_RVA: 0x76f9e94
        protected override void OnShow()
        {
            Draw();
        }

        // PORTED_RVA: 0x76f9ea4
        protected override void OnHide()
        {
        }

        // PORTED_RVA: 0x76f9ea8
        private void Draw()
        {
            UpdatePrice();
            UpdateSoldOrComingSoonStatus();
            UpdateSlotButtonInteractable();
            OnDraw();
        }

        // PORTED_RVA: 0x76f9edc
        private void Redraw()
        {
            UpdateSoldOrComingSoonStatus();
            UpdateSlotButtonInteractable();
            OnRedraw();
        }

        // PORTED_RVA: 0x76f9f08
        private void UpdateSlotButtonInteractable()
        {
            _container.SlotButton.interactable = _model.Description.IsComingSoonUnlocked.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x76fa020
        private void UpdateSoldOrComingSoonStatus()
        {
            _container.UpdateSoldOrComingSoonStatus(
                _model.IsSoldOut,
                _model.Description.IsComingSoonUnlocked.Check(_manager.Player, _manager.EntityContext.Arguments));
        }

        // PORTED_RVA: 0x76fa148
        private void UpdatePrice()
        {
            _container.UpdatePrice(_manager, _payment);
        }

        // PORTED_RVA: 0x76fa16c
        private void OnClaimed()
        {
            Redraw();
        }

        // PORTED_RVA: 0x76fa17c
        private void OnClick()
        {
            OnButtonClicked();
        }

        // PORTED_RVA: 0x76fa18c
        private void Attach()
        {
            _model.OnClaimed += OnClaimed;
            _container.SlotButton.onClick.AddListener(OnClick);
        }

        // PORTED_RVA: 0x76fa274
        private void Detach()
        {
            _container.SlotButton.onClick.RemoveListener(OnClick);
            _model.OnClaimed -= OnClaimed;
        }

        // PORTED_RVA: 0x76fa35c
        protected override void OnDeactivate()
        {
            Detach();
            _payment.Dispose();
            _container.SetActive(false);
        }
    }
}
