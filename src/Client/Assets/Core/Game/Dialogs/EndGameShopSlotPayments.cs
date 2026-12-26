// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopSlotPayments
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.Payment;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopSlotPayments
    {
        private readonly GameManager _manager;
        private readonly Dictionary<EndGameShopItem, (PaymentDescription, IPayment, SingleRewardInfo)> _entries = new Dictionary<EndGameShopItem, (PaymentDescription, IPayment, SingleRewardInfo)>();

        // PORTED_RVA: 0x4d6c0bc
        public EndGameShopSlotPayments(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4d65c4c
        public (IPayment, SingleRewardInfo) Get(EndGameShopItem slot)
        {
            PaymentDescription actualDescription = slot.GetPaymentDescription().GetActualPaymentDescription(_manager.Player);
            if (_entries.TryGetValue(slot, out (PaymentDescription description, IPayment payment, SingleRewardInfo rewardInfo) cached) && cached.description == actualDescription)
            {
                return (cached.payment, cached.rewardInfo);
            }
            cached.payment?.Dispose();
            IPayment payment = FactoryManager.Factory.Build<IPayment>(actualDescription.Type, _manager, actualDescription);
            payment.Init();
            SingleRewardInfo rewardInfo = payment.GetRewardInfo().GetInfo().First();
            _entries[slot] = (actualDescription, payment, rewardInfo);
            return (payment, rewardInfo);
        }

        // PORTED_RVA: 0x4d6c158
        public void Dispose()
        {
            foreach ((_, IPayment payment, _) in _entries.Values)
            {
                payment.Dispose();
            }
            _entries.Clear();
        }
    }
}
