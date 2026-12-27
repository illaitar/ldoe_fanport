// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsSpecialOfferController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Pets;
using Assets.Core.Game.Dialogs.Pets.Info;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.UI.Common.RawImageModel;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsSpecialOfferController : ControllerBase
    {
        [SerializeField]
        private Image _maleGenderImage;

        [SerializeField]
        private Image _femaleGenderImage;

        [SerializeField]
        private Transform _pairPetRoot;

        [SerializeField]
        private RawImageModelContainer _modelRenderer;

        [SerializeField]
        private CustomText _profitLabel;

        [SerializeField]
        private CustomText _priceLabel;

        [SerializeField]
        private CustomText _oldPriceLabel;

        [SerializeField]
        private Button _buyButton;

        private GameManager _manager;
        private IPayment _payment;
        private int _priceMultiplier;
        private DogUiController _petUiController;

        // PORTED_RVA: 0x4ee94a8, 0x4ee7f54
        public event Action OnBought;

        // PORTED_RVA: 0x4eea580
        public void Init(GameManager manager, PetInventoryStack growedPet, IDictionary<string, object> descrNode)
        {
            _manager = manager;

            IDictionary<string, object> rewardNode = descrNode.GetNode("reward");
            IReward reward = FactoryManager.Factory.Build<IReward>(rewardNode.GetString("type", string.Empty), rewardNode);
            reward.Award(manager.Player);

            _maleGenderImage.gameObject.SetActive(growedPet.Gender == 1);
            _femaleGenderImage.gameObject.SetActive(growedPet.Gender == 0);

            IDictionary<string, object> paymentNode = descrNode.GetNode("payment");
            PaymentDescription paymentDescription = FactoryManager.Factory.Build<PaymentDescription>(paymentNode.GetString("type", string.Empty), paymentNode);

            PetInventoryStack pairStack = (PetInventoryStack)growedPet.Clone();
            pairStack.SetGender(growedPet.Gender == 0 ? 1 : 0);
            pairStack.SetColor("0");
            _petUiController = PetDrawHelper.GetPetUiController<DogUiController>(_manager, pairStack, _pairPetRoot, true);
            _petUiController.SetSitAnimation();
            _modelRenderer.StartRender(false);

            _payment = FactoryManager.Factory.Build<IPayment>(paymentDescription.Type, manager, paymentDescription);
            _payment.Init();
            _profitLabel.text = descrNode.GetString("profit", string.Empty);
            _priceMultiplier = descrNode.GetInt("price_multiplier", 0);

            if (_payment.PriceReady)
            {
                _priceLabel.text = _payment.FormatPrice();
                _oldPriceLabel.text = _payment.FormatPrice(_payment.PriceAmount * _priceMultiplier);
            }
            else
            {
                _priceLabel.text = "0";
                _oldPriceLabel.text = "0";
                _payment.OnPriceReady += OnPaymentPriceReady;
            }

            _payment.Complete += OnPaymentComplete;
            _buyButton.onClick.AddListener(OnBuyButtonClick);
        }

        // PORTED_RVA: 0x4eeafcc
        private void OnPaymentPriceReady(IPayment payment)
        {
            _payment.OnPriceReady -= OnPaymentPriceReady;
            _priceLabel.text = _payment.FormatPrice();
            _oldPriceLabel.text = _payment.FormatPrice(_payment.PriceAmount * _priceMultiplier);
        }

        // PORTED_RVA: 0x4eeb230
        private void OnPaymentComplete(string actionid)
        {
            _payment.Complete -= OnPaymentComplete;
            OnBought?.Invoke();
        }

        // PORTED_RVA: 0x4eeb34c
        private void OnBuyButtonClick()
        {
            IdNamePaymentSessionData sessionData = new IdNamePaymentSessionData(_payment.PaymentDescriptionId, "shop_animal_special_pack_rank_3");
            PaymentsManagerModel paymentsModel = _manager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel");
            paymentsModel.PaymentSession.Dispose();
            paymentsModel.PaymentSession.RegisterSession(sessionData);
            _payment.Pay();
        }

        // PORTED_RVA: 0x4eeb468
        public override void Dispose()
        {
            _buyButton.onClick.RemoveListener(OnBuyButtonClick);
            if (_payment != null)
            {
                _payment.OnPriceReady -= OnPaymentPriceReady;
                _payment.Complete -= OnPaymentComplete;
            }
            if (_petUiController != null)
            {
                _petUiController.Dispose();
            }
            _modelRenderer.InterruptRender();
        }

        // PORTED_RVA: 0x4eeb6d4
        public PetsSpecialOfferController()
        {
        }
    }
}
