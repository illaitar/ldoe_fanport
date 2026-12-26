// PORTED_CLASS: Assets.Core.Models.Users.SingleDailyShop
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.SerializableModels;
using Client.Models.Common;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class SingleDailyShop : BasePlayerShop<SingleDailyShopDescription>, IUpdated
    {
        private readonly Dictionary<string, SingleDailyShopSlot> _slots;
        private string _sendSlotId;
        private long _resourceVersionWhenSend;
        private int _sendSlotRewardIndex;
        private int _sendPeriod;

        // PORTED_RVA: 0x5fa7d30
        // PORTED_RVA: 0x5fa7d38
        public int BigSlotState { get; private set; }

        // PORTED_RVA: 0x5fa7d40
        public SingleDailyShop(Player player, SingleDailyShopDescription description, IDictionary<string, object> initNode)
            : base(player, description, initNode)
        {
            _description = description;
            _player = player;
            _sendSlotId = initNode.GetString("sended_slot_id", string.Empty);
            _sendSlotRewardIndex = initNode.GetInt("sended_slot_reward_index", -1);
            _resourceVersionWhenSend = initNode.GetLong("resource_version", _resourceVersionResource.Amount);
            _sendPeriod = initNode.GetInt("send_period", CurrentPeriod);
            BigSlotState = initNode.GetInt("big_slot_state", 0);
            _slots = CreateSlots(initNode);
        }

        // PORTED_RVA: 0x5fa8248
        public void SetClaimedSlot(string slotId, long period)
        {
            if (!string.IsNullOrEmpty(slotId) && CurrentPeriod == period)
            {
                _slots[slotId].SetClaimed();
                _sendSlotId = string.Empty;
                _sendSlotRewardIndex = -1;
            }
        }

        // PORTED_RVA: 0x5fa7f7c
        private Dictionary<string, SingleDailyShopSlot> CreateSlots(IDictionary<string, object> initNode)
        {
            Dictionary<string, SingleDailyShopSlot> slots = new Dictionary<string, SingleDailyShopSlot>();
            IDictionary<string, object> slotsNode = initNode.TryGetNode("slots");
            foreach (string slotId in _description.Slots.Keys)
            {
                IDictionary<string, object> slotNode = slotsNode.TryGetNode(slotId);
                SingleDailyShopSlot slot = new SingleDailyShopSlot(_player, slotId, _description.Slots[slotId], _description.RandomId, slotNode);
                slots.Add(slotId, slot);
            }
            return slots;
        }

        // PORTED_RVA: 0x5fa84d4
        protected override void OnRefreshShop()
        {
            UpdateSlots();
            if (_description.BigSlotRequirement.Check(_player, _player.Context.Arguments))
            {
                BigSlotState = 0;
            }
            else if (_description.MediumSlotRequirement.Check(_player, _player.Context.Arguments))
            {
                BigSlotState = 1;
            }
            else
            {
                BigSlotState = 2;
            }
        }

        // PORTED_RVA: 0x5fa87b4
        protected override void OnSetSentSlotData(string sentSlotId)
        {
            _sendSlotId = sentSlotId;
            _sendSlotRewardIndex = _slots[_sendSlotId].CurrentSlotIndex;
            _resourceVersionWhenSend = _resourceVersionResource.Amount;
            _sendPeriod = CurrentPeriod;
        }

        // PORTED_RVA: 0x5fa88c0
        protected override void OnClearSentSlotData()
        {
            _sendSlotId = string.Empty;
            _sendSlotRewardIndex = -1;
            _resourceVersionWhenSend = _resourceVersionResource.Amount;
            _sendPeriod = CurrentPeriod;
        }

        // PORTED_RVA: 0x5fa89ac
        public void Update(double deltaTime)
        {
            TryToRefreshShopByTime();
        }

        // PORTED_RVA: 0x5fa89f4
        protected override void OnTryToRedeliver(GameManager manager)
        {
            if (HasRedeliverSlot())
            {
                SingleDailyShopSlot slot = _slots[_sendSlotId];
                PaymentDescription paymentDescription = slot.GetRedeliverPaymentDescription(_sendSlotRewardIndex);
                if (paymentDescription is SyncActionPaymentDescription syncActionPaymentDescription)
                {
                    syncActionPaymentDescription.PriceAction(manager).Execute(_player);
                }
                else
                {
                    if (!manager.References.Actions.TryGetValue(paymentDescription.ActionId, out IActionDescription actionDescription))
                    {
                        actionDescription = EmptyActionDescription.Instance;
                    }
                    if (actionDescription.Requirement.Check(_player, _player.Context.Arguments))
                    {
                        actionDescription.Reward.Award(_player, _player.Context.Arguments);
                    }
                }
                if (CurrentPeriod == _sendPeriod)
                {
                    slot.SetClaimed();
                }
            }
            _sendSlotId = string.Empty;
            _sendSlotRewardIndex = -1;
        }

        // PORTED_RVA: 0x5fa8e78
        private bool HasRedeliverSlot()
        {
            if (string.IsNullOrEmpty(_sendSlotId))
            {
                return false;
            }
            SingleDailyShopSlot slot = _slots[_sendSlotId];
            if (slot.IsClaimed || _sendSlotRewardIndex == -1)
            {
                return false;
            }
            return _resourceVersionWhenSend < _resourceVersionResource.Amount;
        }

        // PORTED_RVA: 0x5fa8ff0
        public IEnumerable<SingleDailyShopSlot> GetSlotsModels()
        {
            foreach (string key in _slots.Keys)
            {
                yield return _slots[key];
            }
        }

        // PORTED_RVA: 0x5fa8668
        private void UpdateSlots()
        {
            foreach (SingleDailyShopSlot slot in _slots.Values)
            {
                slot.Refresh();
            }
        }

        // PORTED_RVA: 0x5fa9134
        protected override void OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("big_slot_state", BigSlotState);
            writer.NextValue();
            if (!string.IsNullOrEmpty(_sendSlotId))
            {
                writer.WriteKeyValue("sended_slot_id", _sendSlotId);
                writer.NextValue();
                writer.WriteKeyValue("sended_slot_reward_index", _sendSlotRewardIndex);
                writer.NextValue();
                writer.WriteKeyValue("resource_version", _resourceVersionWhenSend);
                writer.NextValue();
                writer.WriteKeyValue("send_period", _sendPeriod);
                writer.NextValue();
            }
            writer.WriteKey("slots");
            writer.WriteDictionaryStart();
            bool needComma = false;
            foreach (string key in _slots.Keys)
            {
                if (needComma)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(key, (ISerializableObject)_slots[key]);
                needComma = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
