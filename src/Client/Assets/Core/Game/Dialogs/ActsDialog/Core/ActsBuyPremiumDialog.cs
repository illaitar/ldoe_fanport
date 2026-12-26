// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.Core.ActsBuyPremiumDialog
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.ActsDialog.Descriptions;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Manager;
using Assets.Core.Manager.IAPManagers.Models;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.Core
{
    public class ActsBuyPremiumDialog : ModalDialogController
    {
        private IActDescription _actDescription;
        private ActPremiumWindowDescription _description;
        private Action _updateWindowAction;
        private IPayment _payment;
        private List<ActsBuyPremiumChapterItem> _items;
        [SerializeField]
        private ActsBuyPremiumDialogContainer _container;

        // PORTED_RVA: 0x52e92e0
        public void Setup(IActDescription actDescription, Action updateWindow)
        {
            _actDescription = actDescription;
            _description = _actDescription.PremiumWindowDescription;
            _updateWindowAction = updateWindow;
            _container.BuyButton.onClick.AddListener(OnBuyButtonClick);
            BuildPayment();
            Draw();
        }

        // PORTED_RVA: 0x52e93c8
        protected override void OnShow()
        {
            base.OnShow();
            _manager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel").PaymentSession.RegisterSession(new IdNamePaymentSessionData(_payment.PaymentDescriptionId, _description.Id));
        }

        // PORTED_RVA: 0x52ea1c0
        protected override void OnHidden()
        {
            base.OnHidden();
            InnerDispose();
        }

        // PORTED_RVA: 0x52e948c
        private void BuildPayment()
        {
            if (_description?.PremiumPaymentDescription == null)
            {
                return;
            }

            _payment = FactoryManager.Factory.Build<IPayment>(_description.PremiumPaymentDescription.Type, new object[] { _manager, _description.PremiumPaymentDescription });
            _payment.Complete += OnPaymentComplete;
            _payment.Fail += OnPaymentFail;
            _payment.Init();
        }

        // PORTED_RVA: 0x52e97cc
        private void Draw()
        {
            _container.SetTitle(_description.Title);
            _container.SetDescription(_description.Description);
            ActPremiumImageDescription imageDescription = _description.ImageDescription;
            _container.SetImage(_manager.LoadManager.GetSprite(imageDescription.SpriteId), imageDescription.OffsetX, imageDescription.OffsetY);
            _container.SetPriceIcon(!string.IsNullOrEmpty(_payment.PriceIcon) ? _manager.LoadManager.GetSprite(_payment.PriceIcon) : null);
            DrawPrice();
            DrawItems();
        }

        // PORTED_RVA: 0x52e99cc
        private void DrawPrice()
        {
            if (_payment.PriceReady)
            {
                _container.SetPriceAmount(_payment.FormatPrice());
                _container.BuyButton.interactable = _payment.Check();
                DrawSale();
            }
            else
            {
                _container.SetPriceAmount("0");
                _payment.OnPriceReady += OnPaymentPriceReady;
            }
        }

        // PORTED_RVA: 0x52e9c68
        private void DrawItems()
        {
            _container.SetComingSoon(_description.ComingSoonActiveRequirement.Check(_manager.Player, _manager.EntityContext.Arguments), _description.ComingSoonLabel);
            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>("prefab_ActsBuyPremiumChapterItem");
            foreach (ChapterDescription chapter in _actDescription.ChaptersDescriptions)
            {
                IEnumerable<IReward> rewards = chapter.Missions.Select(mission => mission.PremiumReward);
                GameObject instance = UnityEngine.Object.Instantiate(prefab, _container.ItemsRoot);
                ActsBuyPremiumChapterItem item = instance.GetComponent<ActsBuyPremiumChapterItem>();
                item.Init(_manager, rewards, chapter.TitleTerm, chapter.DescriptionTerm, chapter.AccessRequirement.Check(_manager.Player, _manager.EntityContext.Arguments));
                item.Draw();
                _items.Add(item);
            }
        }

        // PORTED_RVA: 0x52ea6dc
        private void OnBuyButtonClick()
        {
            if (_payment.CheckPrice(_manager.Player))
            {
                IdNamePaymentSessionData sessionData = new IdNamePaymentSessionData(_payment.PaymentDescriptionId, _description.Id);
                _manager.Player.TempModelsCollection.Get<PaymentsManagerModel>("PaymentsManagerModel").PaymentSession.RegisterSession(sessionData);
                _payment.Pay();
                return;
            }

            ShopUtility.ShowBuyCoinsDialog(_manager, _payment.ActionDescription.Price);
        }

        // PORTED_RVA: 0x52ea968
        private void OnPaymentPriceReady(IPayment payment)
        {
            _payment.OnPriceReady -= OnPaymentPriceReady;
            _container.SetPriceAmount(_payment.FormatPrice());
            _container.BuyButton.interactable = _payment.Check();
            DrawSale();
        }

        // PORTED_RVA: 0x52ea56c
        private void DrawSale()
        {
            _container.DrawSale(_description.SaleRequirement.Check(_manager.Player, _manager.EntityContext.Arguments), _description.SaleLabel);
        }

        // PORTED_RVA: 0x52eabc8
        private void OnPaymentComplete(string actionId)
        {
            _manager.SoundManager.PlaySound("sounds_interface_buy_ding");
            _payment.Complete -= OnPaymentComplete;
            _updateWindowAction();
            Hide();
        }

        // PORTED_RVA: 0x52ead10
        private void OnPaymentFail()
        {
            _payment.Fail -= OnPaymentFail;
            Hide();
        }

        // PORTED_RVA: 0x52eae10
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x52eae18
        private void DisposePayment()
        {
            if (_payment == null)
            {
                return;
            }

            _payment.OnPriceReady -= OnPaymentPriceReady;
            _payment.Complete -= OnPaymentComplete;
            _payment.Fail -= OnPaymentFail;
            _payment.Dispose();
            _payment = null;
        }

        // PORTED_RVA: 0x52ea1dc
        private void InnerDispose()
        {
            _container.BuyButton.onClick.RemoveListener(OnBuyButtonClick);
            foreach (ActsBuyPremiumChapterItem item in _items)
            {
                item.Dispose();
                UnityEngine.Object.Destroy(item.gameObject);
            }

            _items.Clear();
            DisposePayment();
        }

        // PORTED_RVA: 0x52eb0f8
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x52eb0fc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52eb190
        public ActsBuyPremiumDialog()
        {
            _items = new List<ActsBuyPremiumChapterItem>();
        }
    }
}
