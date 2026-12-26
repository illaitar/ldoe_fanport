// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.SpecialOfferBuyDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Controllers;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class SpecialOfferBuyDialogController : ModalDialogController
    {
        [SerializeField]
        private SpecialOfferBuyDialogContainer _container;

        private IPayment _payment;
        private IReward _hideReward;
        private string _title;

        // PORTED_RVA: 0x4f19f7c
        protected override void OnInit()
        {
            base.OnInit();
            var contentView = _manager.References.ContentViews["special_offer_buy_dialog"];
            _title = contentView.ParamsNode.GetString("name", string.Empty);
            _container.NameLocalize.Term = _title;
            _container.DescriptionLocalize.Term = contentView.ParamsNode.GetString("description", string.Empty);

            var sprite = _manager.LoadManager.GetSprite(contentView.ParamsNode.GetString("sprite", string.Empty));
            _container.Image.sprite = sprite;
            _container.Image.SetMaterial(
                sprite,
                _manager,
                contentView.ParamsNode.GetString("material", string.Empty),
                _container.StandardMaterial);

            _container.ProfitLabel.text = contentView.ParamsNode.GetString("profit", string.Empty);

            var hideRewardNode = contentView.ParamsNode.GetNode("hide_reward");
            _hideReward = FactoryManager.Factory.Build<IReward>(
                hideRewardNode.GetString("type", string.Empty),
                hideRewardNode);

            var paymentNode = contentView.ParamsNode.GetNode("payment");
            var paymentDescription = FactoryManager.Factory.Build<PaymentDescription>(
                paymentNode.GetString("type", string.Empty),
                paymentNode);
            _payment = FactoryManager.Factory.Build<IPayment>(
                paymentDescription.Type,
                _manager,
                paymentDescription);
            _payment.Init();
            _payment.Complete += OnPaymentComplete;
            _payment.Fail += OnPaymentFail;

            DrawPrice();
            DrawVipPoints(contentView.ParamsNode.TryGetNode("vip_points"));
            _container.BuyButton.onClick.AddListener(OnBuyButtonClick);
        }

        // PORTED_RVA: 0x4f1ab04
        private void DrawVipPoints(IDictionary<string, object> vipPointsNode)
        {
            var arguments = new Arguments();
            arguments.AddEntity("player", _manager.Player);
            arguments.AddEntity("character", _manager.Player.Character);

            var requirementNode = vipPointsNode.TryGetNode("requirement");
            var requirement = FactoryManager.Factory.Build<IRequirement>(
                requirementNode.GetString("type", "false"),
                requirementNode);
            var amount = FactoryManager.Factory.Build<IAmount>(
                vipPointsNode.GetValue<object>("points_amount", 0));

            var generatedAmount = amount.Generate(_manager.Player, arguments);
            var passed = requirement.Check(_manager.Player, arguments);
            _container.VipPointsGO.SetSafeActive(passed && generatedAmount > 0.0);
            if (passed)
            {
                _container.VipPointsAmount.text = generatedAmount.ToString();
            }
        }

        // PORTED_RVA: 0x4f1af98
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f1afa0
        protected override void OnHide()
        {
            base.OnHide();
            _hideReward.Award(_manager.Player);
            _payment.Complete -= OnPaymentComplete;
            _payment.Fail -= OnPaymentFail;
            _payment.OnPriceReady -= OnPaymentPriceReady;
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClick);
        }

        // PORTED_RVA: 0x4f1a758
        private void DrawPrice()
        {
            var contentView = _manager.References.ContentViews["special_offer_buy_dialog"];
            var multiplier = contentView.ParamsNode.GetFloat("price_multiplier", 0f);
            if (_payment.PriceReady)
            {
                _container.PriceLabel.text = _payment.FormatPrice();
                _container.OldPriceLabel.SetText(_payment.FormatPrice(_payment.PriceAmount * multiplier));
            }
            else
            {
                _container.PriceLabel.text = "0";
                _container.OldPriceLabel.text = "0";
                _payment.OnPriceReady += OnPaymentPriceReady;
            }
        }

        // PORTED_RVA: 0x4f1b300
        private void OnPaymentPriceReady(IPayment payment)
        {
            _payment.OnPriceReady -= OnPaymentPriceReady;
            var contentView = _manager.References.ContentViews["special_offer_buy_dialog"];
            var multiplier = contentView.ParamsNode.GetFloat("price_multiplier", 0f);
            _container.PriceLabel.text = _payment.FormatPrice();
            _container.OldPriceLabel.SetText(_payment.FormatPrice(_payment.PriceAmount * multiplier));
        }

        // PORTED_RVA: 0x4f1b5f0
        private void OnBuyButtonClick()
        {
            var sessionData = new IdNamePaymentSessionData(_payment.PaymentDescriptionId, _title);
            var paymentsManagerModel = _manager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel");
            paymentsManagerModel.PaymentSession.Dispose();
            paymentsManagerModel.PaymentSession.RegisterSession(sessionData);
            _payment.Pay();
        }

        // PORTED_RVA: 0x4f1b6fc
        private void OnPaymentComplete(string actionId)
        {
            _manager.SoundManager.PlaySound("sounds_interface_buy_ding");
            _payment.Complete -= OnPaymentComplete;
            var contentView = _manager.References.ContentViews["special_offer_buy_dialog"];
            var resultDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ShopResultDialogController>("shop_result");
            resultDialog.SetText(
                contentView.ParamsNode.GetString("result_header", string.Empty),
                contentView.ParamsNode.GetString("result_term", string.Empty));
            resultDialog.Show();
            Hide();
        }

        // PORTED_RVA: 0x4f1b96c
        private void OnPaymentFail()
        {
            _payment.Fail -= OnPaymentFail;
            Hide();
        }

        // PORTED_RVA: 0x4f1ba6c
        public override void Dispose()
        {
            _payment.Complete -= OnPaymentComplete;
            _payment.Fail -= OnPaymentFail;
            _payment.OnPriceReady -= OnPaymentPriceReady;
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClick);
            base.Dispose();
        }

        // PORTED_RVA: 0x4f1bd38
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f1bdcc
        public SpecialOfferBuyDialogController()
        {
        }
    }
}
