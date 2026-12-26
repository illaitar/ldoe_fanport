// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.BaseDurabilityInventoryStack`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Identified;
using Assets.Core.Models.SerializableModels;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public abstract class BaseDurabilityInventoryStack<T> : InventoryStack<T>, IDurabilityInventoryStack, IInventoryStack, IIdentified, ITyped, ISerializableObject
        where T : DurabilityInventoryStackDescription
    {
        private readonly IntPrivate _durabilityValue;
        private readonly IntPrivate _decreaseMaxDurability;
        private readonly IntPrivate _boostMaxDurability;

        // PORTED_RVA: 0x7c0dde4, 0x7c0de80
        public event DurabilityInventoryStackHandler DurabilityChanged;

        // PORTED_RVA: 0x7c0df1c
        public DurabilityInventoryStackDescription DurabilityStackDescription => Description;

        // PORTED_RVA: 0x7c0df30
        public int Durability => _durabilityValue.GetValue();

        // PORTED_RVA: 0x7c0df48
        protected BaseDurabilityInventoryStack(string id, T description, IDictionary<string, object> initNode)
            : this(id, description, initNode, References.Instance)
        {
        }

        // PORTED_RVA: 0x7c0dfd0
        protected BaseDurabilityInventoryStack(string id, T description, IDictionary<string, object> initNode, IClientReferences references)
            : base(id, description, initNode, references)
        {
            _decreaseMaxDurability = new IntPrivate(initNode.GetInt("decrease_durability", 0));
            _boostMaxDurability = new IntPrivate(initNode.GetInt("boost_durability", 0));
            int maxDurability = GetMaximumDurability();
            _durabilityValue = new IntPrivate(Math.Min(initNode.GetInt("durability", maxDurability), maxDurability));
        }

        // PORTED_RVA: 0x7c0e1dc
        public virtual int ChangeDurability(int diff)
        {
            return SetDurability(_durabilityValue.GetValue() + diff);
        }

        // PORTED_RVA: 0x7c0e224
        public int SetDurability(int newDurability)
        {
            int oldDurability = _durabilityValue.GetValue();
            int maxDurability = GetMaximumDurability();
            int decreasedMax = maxDurability - _decreaseMaxDurability.GetValue();
            int upperBound = decreasedMax < 0 ? 0 : (decreasedMax >= maxDurability ? maxDurability : decreasedMax);
            _durabilityValue.SetValue(Math.Max(0, Math.Min(upperBound, newDurability)));
            if (oldDurability != _durabilityValue.GetValue())
            {
                CallDurabilityChanged(oldDurability, _durabilityValue.GetValue());
            }
            return oldDurability - newDurability;
        }

        // PORTED_RVA: 0x7c0e368
        public int GetMaximumDurability()
        {
            return Description.MaxDurability + _boostMaxDurability.GetValue();
        }

        // PORTED_RVA: 0x7c0e39c
        public int GetDecreasedMaximumDurability()
        {
            return GetMaximumDurability() - _decreaseMaxDurability.GetValue();
        }

        // PORTED_RVA: 0x7c0e3f8
        public override int ChangeAmount(int diff)
        {
            return diff;
        }

        // PORTED_RVA: 0x7c0e400
        public override bool CheckMerge(IInventoryStack stack)
        {
            return false;
        }

        // PORTED_RVA: 0x7c0e408
        protected override IDictionary<string, object> GetCloneRawNode()
        {
            return new Dictionary<string, object>
            {
                ["durability"] = _durabilityValue.GetValue(),
                ["boost_durability"] = _boostMaxDurability.GetValue(),
                ["decrease_durability"] = _decreaseMaxDurability.GetValue()
            };
        }

        // PORTED_RVA: 0x7c0e58c
        public override int SetAmount(int amount)
        {
            return 1;
        }

        // PORTED_RVA: 0x7c0e594
        public override int GetAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x7c0e59c
        public override int DefaultMaxAmount()
        {
            return 1;
        }

        // PORTED_RVA: 0x7c0e5a4
        public override bool IsEmpty()
        {
            return false;
        }

        // PORTED_RVA: 0x7c0e5ac
        public void DecreaseMaxDurability(int value)
        {
            _decreaseMaxDurability.SetValue(_decreaseMaxDurability.GetValue() + value);
            ChangeDurability(0);
        }

        // PORTED_RVA: 0x7c0e604
        public void BoostMaxDurability(int value)
        {
            _boostMaxDurability.SetValue(value);
            ChangeDurability(0);
        }

        // PORTED_RVA: 0x7c0e63c
        protected override void OnSerialize(ISerializeWriter writer, bool nextValue)
        {
            if (nextValue)
            {
                writer.NextValue();
            }
            writer.WriteKeyValue("durability", _durabilityValue);
            if (_decreaseMaxDurability.GetValue() != 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("decrease_durability", _decreaseMaxDurability);
            }
            if (_boostMaxDurability.GetValue() != 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("boost_durability", _boostMaxDurability);
            }
        }

        // PORTED_RVA: 0x7c0e964
        private void CallDurabilityChanged(int oldDurability, int newDurability)
        {
            DurabilityChanged?.Invoke(this, oldDurability, newDurability);
            CallChanged();
        }
    }
}
