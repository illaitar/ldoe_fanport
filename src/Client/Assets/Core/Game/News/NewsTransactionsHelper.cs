// PORTED_CLASS: Assets.Core.Game.News.NewsTransactionsHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager;
using I2.Loc;

namespace Assets.Core.Game.News
{
    public class NewsTransactionsHelper
    {
        private readonly LinkedList<string> _packsList;
        private readonly LinkedList<IPayment> _payments;
        private ShopViewDescription _shopDescription;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4878354
        public NewsTransactionsHelper(GameManager manager)
        {
            _manager = manager;
            _packsList = new LinkedList<string>();
            _payments = new LinkedList<IPayment>();
        }

        // PORTED_RVA: 0x4878444
        public string GetTransactionsList(string[] packs)
        {
            if (packs == null || packs.Length == 0)
            {
                return string.Empty;
            }

            _shopDescription = ShopUtility.GetActiveShopViewDescription(_manager);
            for (int i = 0; i < packs.Length; i++)
            {
                if (_manager.References.ShopPacks.TryGetValue(packs[i], out ShopPackViewDescriptionBase packBase) && packBase is ShopPackViewDescription packDescription)
                {
                    IPayment payment = FactoryManager.Factory.Build<IPayment>(packDescription.PaymentDescription.Type, new object[] { _manager, packDescription.PaymentDescription });
                    payment.Init();
                    _payments.AddLast(payment);
                    string price = _manager.PaymentsManagerSupervisor.Context.Model.IsInitialized
                        ? payment.FormatPrice()
                        : LocalizationManager.GetTermTranslation("ui_buy_button");
                    _packsList.AddLast(packs[i] + "-" + price);
                }
            }

            if (_packsList.Count == 0)
            {
                return string.Empty;
            }

            return "&price=" + string.Join("--", _packsList.ToArray());
        }

        // PORTED_RVA: 0x4878a08
        public void Detach()
        {
            foreach (IPayment payment in _payments)
            {
                payment.Dispose();
            }

            _shopDescription = null;
            _payments.Clear();
            _packsList.Clear();
        }
    }
}
