// PORTED_CLASS: Assets.Core.Game.Shop.ShopUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Containers.Packs.Logic;
using Assets.Core.Game.Shop.Controllers;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.PriceInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Shop.Model;
using Assets.Core.Models.Users;
using Models.Model.Transaction;

namespace Assets.Core.Game.Shop
{
    public static class ShopUtility
    {
        // PORTED_RVA: 0x488664c
        public static void UpdateVipPoints(IPayment payment, IShopLogicContainer container, IShopPackModel packModel = default)
        {
            if (payment != null && container is IShopPackVipPointsLogicContainer vipContainer)
            {
                IPayment effectivePayment = GetEffectivePayment(packModel, payment);
                vipContainer.UpdateVipPoints(effectivePayment.GetVipPoints());
            }
        }

        // PORTED_RVA: 0x48867ac
        public static IPayment GetEffectivePayment(IShopPackModel packModel, IPayment basePayment)
        {
            return GetEffectivePayment(packModel, basePayment, 0);
        }

        // PORTED_RVA: 0x48867b4
        public static IPayment GetEffectivePayment(IShopPackModel packModel, IPayment basePayment, int index)
        {
            if (packModel != null)
            {
                ActiveSaleState activeSale = packModel.ActiveSale;
                if (activeSale != null && index >= 0 && activeSale.Items != null && index < activeSale.Items.Count)
                {
                    IPayment salePayment = activeSale.Items[index].SalePayment;
                    if (salePayment != null)
                    {
                        return salePayment;
                    }
                }
            }

            return basePayment;
        }

        // PORTED_RVA: 0x4886970
        public static IList<IPayment> BuildMultiplePayments(GameManager manager, ShopPackViewDescription packViewDescription, IPayment firstPayment)
        {
            if (firstPayment is CompositePayment compositePayment)
            {
                return compositePayment.Payments;
            }

            IList<PaymentDescription> paymentDescriptions = packViewDescription.GetPayments();
            if (paymentDescriptions.Count == 0)
            {
                return Array.Empty<IPayment>();
            }

            List<IPayment> payments = new List<IPayment> { firstPayment };
            for (int i = 1; i < paymentDescriptions.Count; i++)
            {
                PaymentDescription desc = paymentDescriptions[i];
                IPayment payment = FactoryManager.Factory.Build<IPayment>(desc.Type, manager, desc);
                payment.Init();
                payments.Add(payment);
            }

            return payments;
        }

        // PORTED_RVA: 0x48870ac
        public static void ShowBuyCoinsDialog(GameManager manager, double priceAmount)
        {
            ShopViewDescription activeShop = GetActiveShopViewDescription(manager);
            List<string> coinPackIds = activeShop.CategoriesViewDescriptions[activeShop.MoneyCategoryId].PacksId;
            long currentCoins = manager.Player.Context.SyncModels.UserModel.Resources["coins"].Amount;
            if (coinPackIds.Count < 1)
            {
                return;
            }

            ShopPackViewDescription bestPack = null;
            PaymentDescription bestPaymentDesc = null;
            double bestCoins = double.MaxValue;
            for (int i = 0; i < coinPackIds.Count; i++)
            {
                if (manager.References.ShopPacks[coinPackIds[i]] is ShopPackViewDescription packDesc
                    && packDesc.BuildRequirement.Check(manager.Player, null)
                    && packDesc.PaymentDescription != null)
                {
                    PaymentDescription actualPayment = packDesc.PaymentDescription.GetActualPaymentDescription(manager.Player);
                    IShopActionDescription actionDesc = manager.SyncGameManager.BattleEntityContext.References
                        .Get<IShopActionDescription>("shop_actions")[actualPayment.ActionId];
                    double packCoins = actionDesc.Coins;
                    if (packCoins >= priceAmount - currentCoins && packCoins < bestCoins)
                    {
                        bestPaymentDesc = packDesc.PaymentDescription;
                        bestPack = packDesc;
                        bestCoins = packCoins;
                    }
                }
            }

            if (bestPaymentDesc == null)
            {
                return;
            }

            IPayment payment = FactoryManager.Factory.Build<IPayment>(bestPaymentDesc.Type, manager, bestPaymentDesc);
            payment.Init();
            ShopPackCoinDialogController dialog = manager.ModelView.DialogsModel.OverlayDialogs.Get<ShopPackCoinDialogController>("shop_pack_coin");
            dialog.Setup(manager, bestCoins, payment, bestPack);
            dialog.Show();
        }

        // PORTED_RVA: 0x4887a7c
        public static void ShowBuyCoinsDialog(GameManager manager, IPrice price)
        {
            IPriceInfo priceInfo = FactoryManager.Factory.Build<IPriceInfo>(price.Type, manager, price);
            ShowBuyCoinsDialog(manager, priceInfo.Amount);
        }

        // PORTED_RVA: 0x487f030
        public static ShopViewDescription GetActiveShopViewDescription(GameManager manager)
        {
            foreach (ShopViewDescription shopView in manager.References.ShopViews.Values)
            {
                if (shopView.Requirement.Check(manager.Player, null))
                {
                    return shopView;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4887ca4
        public static ShopViewDescription GetActiveShopViewDescription(Player player)
        {
            foreach (ShopViewDescription shopView in player.References.ShopViews.Values)
            {
                if (shopView.Requirement.Check(player, null))
                {
                    return shopView;
                }
            }

            return null;
        }

        // PORTED_RVA: 0x487f5dc
        public static IEnumerable<ShopPackViewDescriptionBase> GetCategoryActivePacks(GameManager manager, ShopCategoryViewDescription description)
        {
            return description.PacksId
                .Select(packId => manager.References.ShopPacks[packId])
                .Where(pack => pack.BuildRequirement.Check(manager.Player, null));
        }

        // PORTED_RVA: 0x684fcb0
        public static void Shuffle<T>(IList<T> list)
        {
            Random random = new Random();
            int n = list.Count;
            while (n > 1)
            {
                int k = random.Next(n);
                n--;
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }
        }
    }
}
