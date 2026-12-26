// PORTED_CLASS: Assets.Core.Models.Users.SingleDailyShopSlot
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Model;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class SingleDailyShopSlot : IPlayerShopSlot, IModel, ISerializableObject
    {
        private readonly string _randomId;
        private readonly Player _player;
        private readonly SingleDailyShopSlotDescription _description;

        // PORTED_RVA: 0x5fa9d08
        // PORTED_RVA: 0x5fa9da4
        public event Action OnRefreshed;
        // PORTED_RVA: 0x5fa9e40
        // PORTED_RVA: 0x5fa9edc
        public event Action OnClaimed;

        // PORTED_RVA: 0x5fa9f78
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5fa9f80
        // PORTED_RVA: 0x5fa9f88
        public bool IsClaimed { get; private set; }
        // PORTED_RVA: 0x5fa9f90
        // PORTED_RVA: 0x5fa9f98
        public int CurrentSlotIndex { get; private set; } = -1;
        // PORTED_RVA: 0x5fa9fa0
        public string Id { get; }

        // PORTED_RVA: 0x5fa8348
        public SingleDailyShopSlot(Player player, string id, SingleDailyShopSlotDescription slotDescription, string randomId, IDictionary<string, object> initNode)
        {
            Id = id;
            _player = player;
            _randomId = randomId;
            _description = slotDescription;
            if (initNode == EmptyRaw.Default)
            {
                Refresh();
            }
            else
            {
                CurrentSlotIndex = initNode.GetInt("current_reward_index", 0);
                IsClaimed = initNode.GetBool("is_claimed", false);
            }
        }

        // PORTED_RVA: 0x5fa8f84
        public PaymentDescription GetRedeliverPaymentDescription(int sendedSlotRewardIndex)
        {
            return _description.SlotVariants[sendedSlotRewardIndex].PaymentDescription;
        }

        // PORTED_RVA: 0x5fa9fa8
        private void CallRefreshed()
        {
            OnRefreshed?.Invoke();
        }

        // PORTED_RVA: 0x5fa9fc4
        private void CallClaimed()
        {
            OnClaimed?.Invoke();
        }

        // PORTED_RVA: 0x5fa8324
        public void SetClaimed()
        {
            IsClaimed = true;
            OnClaimed?.Invoke();
        }

        // PORTED_RVA: 0x5fa90a4
        public void Refresh()
        {
            SingleDailyShopSlotVariantDescription variant = CalculateRandomSlot();
            CurrentSlotIndex = _description.SlotVariants.IndexOf(variant);
            IsClaimed = false;
            OnRefreshed?.Invoke();
        }

        // PORTED_RVA: 0x5faa6b4
        public ValueTuple<PaymentDescription, bool, string> GetSlotData()
        {
            SingleDailyShopSlotVariantDescription variant = _description.SlotVariants[CurrentSlotIndex];
            return (variant.PaymentDescription, IsClaimed, variant.CustomTitle);
        }

        // PORTED_RVA: 0x5fa9fe0
        private SingleDailyShopSlotVariantDescription CalculateRandomSlot()
        {
            Arguments.Arguments args = Arguments.Arguments.GetFromPool();
            args.AddEntity("player", _player);
            args.AddEntity("location", _player.Context.Location);
            args.Set("random", _randomId);

            List<SingleDailyShopSlotVariantDescription> available = new List<SingleDailyShopSlotVariantDescription>();
            float totalWeight = 0f;
            for (int i = 0; i < _description.SlotVariants.Count; i++)
            {
                if (_description.RewardsCanRepeat || i != CurrentSlotIndex)
                {
                    SingleDailyShopSlotVariantDescription variant = _description.SlotVariants[i];
                    if (variant.Requirement.Check(_player, args))
                    {
                        available.Add(variant);
                        totalWeight += (float)variant.Weight.Generate(_player, args);
                    }
                }
            }

            float roll = _player.Get<RandomModels>("randoms")[_randomId].FromRange(0f, 1f, true);
            SingleDailyShopSlotVariantDescription result = available[available.Count - 1];
            float currentWeight = 0f;
            for (int i = 0; i < available.Count; i++)
            {
                SingleDailyShopSlotVariantDescription variant = available[i];
                float weight = (float)variant.Weight.Generate(_player, args);
                if (i == available.Count - 1)
                {
                    result = variant;
                    break;
                }
                currentWeight += weight;
                if (currentWeight / totalWeight >= roll)
                {
                    result = variant;
                    break;
                }
            }

            args.Release();
            return result;
        }

        // PORTED_RVA: 0x5faa74c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("current_reward_index", CurrentSlotIndex);
            writer.NextValue();
            writer.WriteKeyValue("is_claimed", IsClaimed);
            writer.WriteDictionaryEnd();
        }
    }
}
