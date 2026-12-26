// PORTED_CLASS: Assets.Core.Models.Resources.RecoveryResource
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.SerializableModels;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public sealed class RecoveryResource : Resource<RecoveryResourceDescription>, IMaximizedResource, IResource, IIdentified, ITyped, IModel, ISerializableObject
    {
        private readonly DoublePrivate _amountValue;
        private long _lastRecoveryTs;

        // PORTED_RVA: 0x5c32ac0
        public override bool IsDefault => false;

        // PORTED_RVA: 0x5c32ac8
        public float Maximum => (float)Description.MaxAmount.GetValue();

        // PORTED_RVA: 0x5c32b20
        public RecoveryResource(string id, RecoveryResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _amountValue = new DoublePrivate(initNode.GetDouble("amount", description.MaxAmount.GetValue()));
            _lastRecoveryTs = initNode.GetLong("ts", 0L);
        }

        // PORTED_RVA: 0x5c32c4c
        protected override void InnerSetAmount(double value)
        {
            double oldValue = _amountValue.GetValue();
            if (oldValue >= Maximum && value < Maximum)
            {
                _lastRecoveryTs = (long)Entity.Context.TsNow.Now;
            }
            _amountValue.SetValue(value);
            if (oldValue - value != 0.0 && !double.IsNaN(oldValue - value))
            {
                CallAmountChanged(oldValue, value);
            }
        }

        // PORTED_RVA: 0x5c32e54
        public override double GetAmount()
        {
            Update();
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5c32e78
        public void Update()
        {
            double oldValue = _amountValue.GetValue();
            if (oldValue >= Maximum)
            {
                return;
            }

            if (!Description.RecoveryPeriod.TryGetRecoveryInfo(Entity.Context.TsNow, _lastRecoveryTs, out (int count, long newTs) info))
            {
                return;
            }

            _lastRecoveryTs = info.newTs;
            double newValue = oldValue + Description.AddAmount.GetValue() * info.count;
            _amountValue.SetValue(Math.Min(Maximum, newValue));
            double diff = newValue - oldValue;
            if (diff != 0.0 && !double.IsNaN(diff))
            {
                CallAmountChanged(oldValue, _amountValue.GetValue());
            }
        }

        // PORTED_RVA: 0x5c330e4
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            writer.WriteKeyValue("amount", _amountValue);
            writer.NextValue();
            writer.WriteKeyValue("ts", _lastRecoveryTs);
            return true;
        }
    }
}
