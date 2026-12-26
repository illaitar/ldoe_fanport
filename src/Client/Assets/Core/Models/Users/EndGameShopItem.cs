// PORTED_CLASS: Assets.Core.Models.Users.EndGameShopItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class EndGameShopItem : IModel, ISerializableObject
    {
        private readonly Player _player;

        // PORTED_RVA: 0x5f724bc
        // PORTED_RVA: 0x5f72720
        public event Action OnClaimed;

        // PORTED_RVA: 0x5f73ba8
        public EndGameShopItemDescription Description { get; }
        // PORTED_RVA: 0x5f73bb0
        // PORTED_RVA: 0x5f73bb8
        public int AvailableAmount { get; private set; }
        // PORTED_RVA: 0x5f73bc0
        public string CategoryId { get; }

        // PORTED_RVA: 0x5f7303c
        public bool IsSoldOut => AvailableAmount <= 0 && !Description.IsRefreshable;

        // PORTED_RVA: 0x5f73bc8
        // PORTED_RVA: 0x5f73bd0
        public ValueTuple<bool, bool> AvailableToBuySlotData { get; private set; }
        // PORTED_RVA: 0x5f73bd8
        public string Id { get; }

        // PORTED_RVA: 0x5f73be0
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f727f4
        public EndGameShopItem(string id, Player player, EndGameShopItemDescription slotDescription, string categoryId, IDictionary<string, object> initNode)
        {
            Id = id;
            _player = player;
            Description = slotDescription;
            CategoryId = categoryId;
            AvailableAmount = initNode == EmptyRaw.Default
                ? Description.MaxAvailableItemsCount
                : initNode.GetInt("items_available", 0);
            bool hideBuyState = initNode.GetBool("hide_buy_state", false);
            bool slotLastBuyCheck = initNode.GetBool("slot_last_buy_check", false);
            AvailableToBuySlotData = (hideBuyState, slotLastBuyCheck);
        }

        // PORTED_RVA: 0x5f73be8
        private void CallClaimed()
        {
            OnClaimed?.Invoke();
        }

        // PORTED_RVA: 0x5f73c04
        public void UpdateSlotShowData(bool hideBuyState, bool slotLastBuyCheck)
        {
            AvailableToBuySlotData = (hideBuyState, slotLastBuyCheck);
        }

        // PORTED_RVA: 0x5f73070
        public PaymentDescription GetPaymentDescription()
        {
            return Description.PaymentDescription;
        }

        // PORTED_RVA: 0x5f736f4
        public void Claim()
        {
            AvailableAmount = Math.Max(AvailableAmount - 1, 0);
            if (Description.IsRefreshable && AvailableAmount == 0)
            {
                AvailableAmount = Description.MaxAvailableItemsCount;
            }
            OnClaimed?.Invoke();
        }

        // PORTED_RVA: 0x5f73c7c
        public ValueTuple<PaymentDescription, int> GetSlotData()
        {
            return (Description.PaymentDescription, AvailableAmount);
        }

        // PORTED_RVA: 0x5f73cec
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("items_available", AvailableAmount);
            writer.NextValue();
            writer.WriteKeyValue("hide_buy_state", AvailableToBuySlotData.Item1);
            writer.NextValue();
            writer.WriteKeyValue("slot_last_buy_check", AvailableToBuySlotData.Item2);
            writer.WriteDictionaryEnd();
        }
    }
}
