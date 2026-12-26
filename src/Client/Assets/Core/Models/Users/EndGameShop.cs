// PORTED_CLASS: Assets.Core.Models.Users.EndGameShop
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Game.Shop.Views.Payment;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Extensions;

namespace Assets.Core.Models.Users
{
    public class EndGameShop : BasePlayerShop<EndGameShopDescription>
    {
        private readonly Dictionary<string, EndGameShopItem> _slots;
        private string _sendSlotId;
        private int _slotAmountAvailableWhenSend;
        private long _resourceVersionWhenSend;

        // PORTED_RVA: 0x5f71b98
        // PORTED_RVA: 0x5f71c34
        public event Action Changed;

        // PORTED_RVA: 0x5f71cd0
        public EndGameShop(Player player, EndGameShopDescription description, IDictionary<string, object> initNode)
            : base(player, description, initNode)
        {
            _slots = new Dictionary<string, EndGameShopItem>();
            _slots = CreateSlots(initNode);
        }

        // PORTED_RVA: 0x5f722f4
        protected override void OnActivate()
        {
            base.OnActivate();
            foreach (EndGameShopItem item in _slots.Values)
            {
                item.OnClaimed += OnSlotClaimed;
            }
        }

        // PORTED_RVA: 0x5f72558
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            foreach (EndGameShopItem item in _slots.Values)
            {
                item.OnClaimed -= OnSlotClaimed;
            }
        }

        // PORTED_RVA: 0x5f727bc
        private void OnSlotClaimed()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f727d8
        private void CallChanged()
        {
            Changed?.Invoke();
        }

        // PORTED_RVA: 0x5f71db4
        private Dictionary<string, EndGameShopItem> CreateSlots(IDictionary<string, object> initNode)
        {
            Dictionary<string, EndGameShopItem> result = new Dictionary<string, EndGameShopItem>();
            IDictionary<string, object> slotsNode = initNode.TryGetNode("slots");
            foreach (string categoryId in _description.Categories.Keys)
            {
                EndGameShopCategoryDescription category = _description.Categories[categoryId];
                foreach (EndGameShopBlockDescription block in category.Blocks)
                {
                    foreach (string slotId in block.Slots.Keys)
                    {
                        IDictionary<string, object> slotNode = slotsNode.TryGetNode(slotId);
                        EndGameShopItem item = new EndGameShopItem(slotId, _player, block.Slots[slotId], category.Id, slotNode);
                        result.Add(slotId, item);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x5f729d0
        protected override void OnRefreshShop()
        {
        }

        // PORTED_RVA: 0x5f729d4
        protected override void OnSetSentSlotData(string sentSlotId)
        {
            _sendSlotId = sentSlotId;
            _slotAmountAvailableWhenSend = _slots[_sendSlotId].AvailableAmount;
            _resourceVersionWhenSend = _resourceVersionResource.Amount;
        }

        // PORTED_RVA: 0x5f72acc
        protected override void OnClearSentSlotData()
        {
            _sendSlotId = string.Empty;
            _resourceVersionWhenSend = _resourceVersionResource.Amount;
        }

        // PORTED_RVA: 0x5f72b9c
        public int GetAvailableSlotsCount(GameManager manager)
        {
            int count = 0;
            foreach (string slotId in _slots.Keys)
            {
                EndGameShopItem slot = _slots[slotId];
                if (slot.AvailableAmount <= 0 && !slot.Description.IsRefreshable)
                {
                    continue;
                }

                PaymentDescription paymentDescription = slot.Description.PaymentDescription.GetActualPaymentDescription(manager.Player);
                if (paymentDescription is SyncActionPaymentDescription syncPaymentDescription)
                {
                    ISyncPriceAction syncAction = syncPaymentDescription.PriceAction(manager);
                    if (syncAction.Check(manager.Player, manager.EntityContext.Arguments))
                    {
                        count++;
                    }
                }
                else
                {
                    if (manager.References.Actions.TryGetValue(paymentDescription.ActionId, out IActionDescription actionDescription))
                    {
                        if (actionDescription.Check(manager.Player, manager.EntityContext.Arguments))
                        {
                            count++;
                        }
                    }
                }
            }
            return count;
        }

        // PORTED_RVA: 0x5f73088
        public EndGameShopItem GetSlot(string slotId)
        {
            return _slots[slotId];
        }

        // PORTED_RVA: 0x5f730e0
        protected override void OnTryToRedeliver(GameManager manager)
        {
            if (HasRedeliverSlot())
            {
                EndGameShopItem slot = _slots[_sendSlotId];
                PaymentDescription paymentDescription = slot.Description.PaymentDescription.GetActualPaymentDescription(manager.Player);
                if (paymentDescription == null)
                {
                    var _ = manager.References;
                    throw new NullReferenceException();
                }

                if (paymentDescription is SyncActionPaymentDescription syncPaymentDescription)
                {
                    syncPaymentDescription.PriceAction(manager).Reward.Award(_player);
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

                slot.Claim();
            }

            _sendSlotId = string.Empty;
            _resourceVersionWhenSend = _resourceVersionResource.Amount;
        }

        // PORTED_RVA: 0x5f735ec
        private bool HasRedeliverSlot()
        {
            if (string.IsNullOrEmpty(_sendSlotId))
            {
                return false;
            }

            if (_slots[_sendSlotId].AvailableAmount != _slotAmountAvailableWhenSend)
            {
                return false;
            }

            return _resourceVersionWhenSend < _resourceVersionResource.Amount;
        }

        // PORTED_RVA: 0x5f7379c
        protected override void OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKey("slots");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (string slotId in _slots.Keys)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKey(slotId);
                writer.WriteValue(_slots[slotId]);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
