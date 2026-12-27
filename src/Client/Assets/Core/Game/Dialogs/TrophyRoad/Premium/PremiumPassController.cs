// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumPassController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.PackLogic;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Packs.TrophyRoadPremium;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.Shop.Model;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumPassController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly PremiumPassContainer _container;
        private readonly PremiumPassDescription _description;
        private readonly ShopPackViewDescription _shopPackViewDescription;
        private readonly IPayment _payment;
        private readonly ShopPacksLogicSupervisor _logicSupervisor;
        private readonly ITrophyRoadModel _model;
        private readonly List<PremiumBonusController> _bonusControllers;
        private readonly PremiumSpecialBonusController _specialBonusController;
        private readonly IShopPackModel _shopPackModel;

        // PORTED_RVA: 0x4e0ea2c
        // PORTED_RVA: 0x4e0eac8
        public event PaymentCompleteHandler PaymentComplete = delegate { };

        // PORTED_RVA: 0x4e0eb64
        public PremiumPassController(GameManager manager, PremiumPassContainer container, PremiumPassDescription description, IPayment payment, ShopPackViewDescription shopPackViewDescription)
        {
            _manager = manager;
            _container = container;
            _description = description;
            _shopPackViewDescription = shopPackViewDescription;
            _shopPackModel = _manager.Player.ShopModel.GetPackModel<DefaultShopPackModel>(_shopPackViewDescription.Id);
            _payment = payment;
            _bonusControllers = new List<PremiumBonusController>(description.Bonuses.Count);
            _specialBonusController = new PremiumSpecialBonusController(_manager, _container.SpecialBonusContainer, _description.SpecialBonus);
            _logicSupervisor = new ShopPacksLogicSupervisor(_manager, _description.Logics, _container, _shopPackModel);
            _model = _manager.Player.TrophyRoad;
        }

        // PORTED_RVA: 0x4e0ef44
        protected override void OnActivate()
        {
            _container.SetTitle(_description.Title);
            _container.SetPremiumTimerLabel(_description.PremiumTimerLabel);
            InitInternalControllers();
            InitPrice();
            InitLogicSupervisor();
            if (_description.ShowVipPoints)
            {
                ShopUtility.UpdateVipPoints(_payment, _container);
            }

            Attach();
        }

        // PORTED_RVA: 0x4e0f720
        public void Update()
        {
            _logicSupervisor.Update();
            UpdatePremiumDuration();
        }

        // PORTED_RVA: 0x4e0f5c0
        private void Attach()
        {
            _container.BuyButton.onClick.AddListener(OnBuyButtonClicked);
            _payment.Complete += CallPaymentComplete;
        }

        // PORTED_RVA: 0x4e0f810
        private void OnBuyButtonClicked()
        {
            if (_payment.CheckPrice(_manager.Player))
            {
                ShopPackPaymentSessionData sessionData = new ShopPackPaymentSessionData(_shopPackModel);
                PaymentsManagerModel paymentsModel = _manager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel");
                paymentsModel.PaymentSession.Dispose();
                paymentsModel.PaymentSession.RegisterSession(sessionData);
                _payment.Pay();
            }
            else
            {
                ShopUtility.ShowBuyCoinsDialog(_manager, _payment.PriceAmount);
            }
        }

        // PORTED_RVA: 0x4e0f9d0
        private void CallPaymentComplete(string actionId)
        {
            PaymentComplete.Invoke(actionId);
        }

        // PORTED_RVA: 0x4e0f9f0
        private void Detach()
        {
            _payment.Complete -= CallPaymentComplete;
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }

        // PORTED_RVA: 0x4e0fb50
        public void HidePreview()
        {
            _specialBonusController.HidePreview();
        }

        // PORTED_RVA: 0x4e0efc8
        private void InitInternalControllers()
        {
            foreach (PremiumBonusDescription bonusDescription in _description.Bonuses)
            {
                PremiumBonusContainer bonusContainer = _container.CreateBonus(_description.BonusOffsetStep * _bonusControllers.Count);
                PremiumBonusController bonusController = new PremiumBonusController(_manager, bonusContainer, bonusDescription);
                bonusController.Activate();
                _bonusControllers.Add(bonusController);
            }

            _specialBonusController.Activate();
        }

        // PORTED_RVA: 0x4e0fbdc
        private void DisposeInternalControllers()
        {
            _specialBonusController.Deactivate();
            foreach (PremiumBonusController controller in _bonusControllers)
            {
                _container.RemoveBonus(controller.Container);
                controller.Deactivate();
            }

            _bonusControllers.Clear();
        }

        // PORTED_RVA: 0x4e0f3b0
        private void InitPrice()
        {
            if (_payment.PriceReady)
            {
                SetPrice(_payment);
                return;
            }

            _payment.OnPriceReady += OnPriceReady;
        }

        // PORTED_RVA: 0x4e0fe44
        private void OnPriceReady(IPayment payment)
        {
            _payment.OnPriceReady -= OnPriceReady;
            SetPrice(payment);
        }

        // PORTED_RVA: 0x4e0fd78
        private void SetPrice(IPayment payment)
        {
            UpdatePremiumDuration();
            _container.SetBuyButtonActive(payment.Check());
        }

        // PORTED_RVA: 0x4e0f748
        private void UpdatePremiumDuration()
        {
            var (_, _, remainingTime) = _model.GetPremiumInfo();
            _container.SetPremiumDuration(remainingTime, _description.DurationLabel);
        }

        // PORTED_RVA: 0x4e0ff48
        private void DisposePrice()
        {
            _payment.OnPriceReady -= OnPriceReady;
            _payment.Dispose();
        }

        // PORTED_RVA: 0x4e0f520
        private void InitLogicSupervisor()
        {
            _logicSupervisor.OnStateChanged += OnSupervisorStateChanged;
            _logicSupervisor.Init();
        }

        // PORTED_RVA: 0x4e100a0
        private void OnSupervisorStateChanged(IShopPackLogic logic)
        {
            _container.SetBuyButtonActive(_payment.Check());
        }

        // PORTED_RVA: 0x4e10164
        private void DisposeLogicSupervisor()
        {
            _logicSupervisor.OnStateChanged -= OnSupervisorStateChanged;
            _logicSupervisor.Dispose();
        }

        // PORTED_RVA: 0x4e10204
        protected override void OnDeactivate()
        {
            Detach();
            DisposeLogicSupervisor();
            DisposePrice();
            DisposeInternalControllers();
        }
    }
}
