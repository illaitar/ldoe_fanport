// PORTED_CLASS: Assets.Core.Models.Resources.LimitedResource
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public class LimitedResource : Resource<LimitedResourceDescription>, IMaximizedResource, IResource, IIdentified, ITyped, IModel, ISerializableObject
    {
        private readonly DoublePrivate _amountValue;
        private readonly DoublePrivate _boostValue;
        private readonly DoublePrivate _decreaseValue;

        // PORTED_RVA: 0x5c16278
        // PORTED_RVA: 0x5c16314
        public event ResourceAmountHandler BoostChanged;

        // PORTED_RVA: 0x5c163b0
        public override bool IsDefault => MathHelper.Approximately(_amountValue.GetValue(), Description.Default)
            && _boostValue.GetValue() == 0.0
            && _decreaseValue.GetValue() == 0.0
            && AddedAmount == 0.0;

        // PORTED_RVA: 0x5c16488
        public float Maximum => (float)(Description.MaxAmount.GetValue() + _boostValue.GetValue());

        public double BoostAmount
        {
            // PORTED_RVA: 0x5c16500
            get => _boostValue.GetValue();
            // PORTED_RVA: 0x5c16530
            set
            {
                double oldBoost = _boostValue.GetValue();
                _boostValue.SetValue(value);
                BoostChanged?.Invoke(this, oldBoost, _boostValue.GetValue());
            }
        }

        public double DecreaseAmount
        {
            // PORTED_RVA: 0x5c16470
            get => _decreaseValue.GetValue();
            // PORTED_RVA: 0x5c16608
            set
            {
                double oldBoost = _boostValue.GetValue();
                double oldDecrease = _decreaseValue.GetValue();
                _decreaseValue.SetValue(Math.Max(0.0, value));
                SetAmount(_amountValue.GetValue());
                double newBoost = _boostValue.GetValue();
                double newDecrease = _decreaseValue.GetValue();
                BoostChanged?.Invoke(this, oldBoost - oldDecrease, newBoost - newDecrease);
            }
        }

        private double _boost
        {
            // PORTED_RVA: 0x5c16518
            get => _boostValue.GetValue();
            // PORTED_RVA: 0x5c165b4
            set => _boostValue.SetValue(value);
        }

        private double _decrease
        {
            // PORTED_RVA: 0x5c165f0
            get => _decreaseValue.GetValue();
            // PORTED_RVA: 0x5c16744
            set => _decreaseValue.SetValue(value);
        }

        // PORTED_RVA: 0x5c1675c
        public LimitedResource(string id, LimitedResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _amountValue = new DoublePrivate(initNode.GetDouble("amount", description.Default));
            _boostValue = new DoublePrivate(initNode.GetDouble("boost", 0.0));
            _decreaseValue = new DoublePrivate(initNode.GetDouble("decrease", 0.0));
        }

        // PORTED_RVA: 0x5c168f4
        public override IResource Clone()
        {
            LimitedResource clone = (LimitedResource)FactoryManager.Factory.Build<IResource>(Description.Type, Id, Description, EmptyRaw.Default, Entity);
            clone.SetAmount(GetAmount());
            clone.BoostAmount = _boostValue.GetValue();
            clone.DecreaseAmount = _decreaseValue.GetValue();
            return clone;
        }

        // PORTED_RVA: 0x5c16bf0
        protected override void InnerSetAmount(double value)
        {
            double oldValue = _amountValue.GetValue();
            double maxValue = GetMaxResourceValue(oldValue);
            _amountValue.SetValue(Math.Min(value, maxValue));
            CallAmountChanged(oldValue, _amountValue.GetValue());
        }

        // PORTED_RVA: 0x5c16cd0
        private double GetMaxResourceValue(double oldValue)
        {
            if (Description.DontCutOverlappedAmount)
            {
                return Math.Max(oldValue, Maximum - _decreaseValue.GetValue());
            }
            return Maximum - _decreaseValue.GetValue();
        }

        // PORTED_RVA: 0x5c16dac
        public override double GetAmount()
        {
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5c16dc4
        public void SetDecreaseAmount(double value)
        {
            double oldBoost = _boostValue.GetValue();
            double oldDecrease = _decreaseValue.GetValue();
            _decreaseValue.SetValue(Math.Max(0.0, value));
            SetAmount(_amountValue.GetValue());
            double newBoost = _boostValue.GetValue();
            double newDecrease = _decreaseValue.GetValue();
            BoostChanged?.Invoke(this, oldBoost - oldDecrease, newBoost - newDecrease);
        }

        // PORTED_RVA: 0x5c165cc
        private void CallBoostChanged(double oldAmount, double newAmount)
        {
            BoostChanged?.Invoke(this, oldAmount, newAmount);
        }

        // PORTED_RVA: 0x5c16ed0
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            double amount = _amountValue.GetValue();
            bool hasData = amount != Description.Default;
            if (hasData)
            {
                writer.WriteKeyValue("amount", _amountValue);
            }

            if (_boostValue.GetValue() != 0.0)
            {
                if (amount != Description.Default)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue("boost", _boostValue);
                hasData = true;
            }

            if (_decreaseValue.GetValue() != 0.0)
            {
                if (hasData)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue("decrease", _decreaseValue);
                hasData = true;
            }

            return hasData;
        }
    }
}
