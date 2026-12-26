// PORTED_CLASS: Assets.Core.Models.Resources.Resource`1
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public abstract class Resource<TDescription> : IResource, IIdentified, ITyped, IModel, ISerializableObject where TDescription : IResourceDescription
    {
        // PORTED_RVA: 0x7a6b374
        // PORTED_RVA: 0x7a6b410
        public event ResourceAmountHandler AmountChanged;

        // PORTED_RVA: 0x7a6b4ac
        // PORTED_RVA: 0x7a6b548
        public event ResourceAmountHandler AmountStartChanging;

        // PORTED_RVA: 0x7a6b5e4
        public bool IsSerializable => Description.Serializable;

        // PORTED_RVA: 0x7a6b688
        // PORTED_RVA: 0x7a6b690
        public double AddedAmount { get; private set; }

        // PORTED_RVA: 0x7a6b698
        public string Type => Description.Type;

        // PORTED_RVA: 0x7a6b738
        public virtual bool IsDefault => AddedAmount == 0.0;

        // PORTED_RVA: 0x7a6b748
        public string Id { get; }

        // PORTED_RVA: 0x7a6b750
        public IEntity Entity { get; }

        // PORTED_RVA: 0x7a6b758
        public TDescription Description { get; }

        // PORTED_RVA: 0x7a6b760
        protected Resource(string id, TDescription description, IDictionary<string, object> initNode, IEntity entity)
        {
            Id = id;
            Description = description;
            Entity = entity;
            AddedAmount = initNode.GetDouble("added_amount", 0.0);
        }

        // PORTED_RVA: 0x7a6b810
        public void SetAmount(double value)
        {
            InnerSetAmount(value);
        }

        // PORTED_RVA: 0x7a6b820
        public void AddAmount(double value)
        {
            if (!Description.ChangeAmountNeedForPlayerAccept)
            {
                SetAmount(GetAmount() + value);
                return;
            }

            AddedAmount += value;
            double amount = GetAmount();
            CallAmountChanged(amount, amount);
        }

        // PORTED_RVA: 0x7a6b948
        public void AcceptAddedAmount()
        {
            double addedAmount = AddedAmount;
            if (addedAmount == 0.0)
            {
                return;
            }

            AddedAmount = 0.0;
            SetAmount(addedAmount + GetAmount());
        }

        // PORTED_RVA: 0x62b8b7c
        public T GetDescription<T>() where T : IResourceDescription
        {
            return (T)(object)Description;
        }

        protected abstract void InnerSetAmount(double value);

        public abstract double GetAmount();

        // PORTED_RVA: 0x7a6b9a0
        public virtual IResource Clone()
        {
            IResource clone = FactoryManager.Factory.Build<IResource>(Description.Type, Id, Description, EmptyRaw.Default, Entity);
            clone.SetAmount(GetAmount());
            return clone;
        }

        // PORTED_RVA: 0x7a6bccc
        protected void CallAmountChanged(double oldValue, double newValue)
        {
            AmountStartChanging?.Invoke(this, oldValue, newValue);
            double current = GetAmount();
            AmountChanged?.Invoke(this, AmountWasChanged(newValue, current) ? current : oldValue, current);
            CryptoManager.LastChangeTs++;
            if (Description.IsChange)
            {
                CryptoManager.SetDirty();
                if (newValue <= 0.0 && Description.NeedForcedSaveWhenLessThenZero)
                {
                    CryptoManager.SetForcedSave();
                }
            }
        }

        // PORTED_RVA: 0x7a6bf54
        private static bool AmountWasChanged(double newValue, double amount)
        {
            return Math.Abs(amount - newValue) > 0.001;
        }

        // PORTED_RVA: 0x7a6bfc4
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            if (OnSerialize(writer) && AddedAmount != 0.0)
            {
                writer.NextValue();
            }

            if (AddedAmount != 0.0)
            {
                writer.WriteKeyValue("added_amount", AddedAmount);
            }

            writer.WriteDictionaryEnd();
        }

        protected abstract bool OnSerialize(ISerializeWriter writer);
    }
}
