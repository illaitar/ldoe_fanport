// PORTED_CLASS: Assets.Core.Models.Resources.StaticResource
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources.Description;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Resources
{
    public class StaticResource : Resource<StaticResourceDescription>
    {
        private readonly DoublePrivate _amountValue;

        // PORTED_RVA: 0x5c34214
        public override bool IsDefault => _amountValue.GetValue() == Description.Default && AddedAmount == 0.0;

        // PORTED_RVA: 0x5c342a0
        public StaticResource(string id, StaticResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _amountValue = new DoublePrivate(initNode.GetDouble("amount", description.Default));
            if (Description.Init && _amountValue.GetValue() < 1.0)
            {
                _amountValue.SetValue(Random.Range(1, 0x3fffffff));
            }
        }

        // PORTED_RVA: 0x5c34408
        protected override void InnerSetAmount(double value)
        {
            double oldValue = _amountValue.GetValue();
            _amountValue.SetValue(value);
            CallAmountChanged(oldValue, value);
        }

        // PORTED_RVA: 0x5c34490
        public override double GetAmount()
        {
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5c344a8
        protected override bool OnSerialize(ISerializeWriter writer)
        {
            if (!IsDefault)
            {
                writer.WriteKeyValue("amount", _amountValue);
            }
            return !IsDefault;
        }
    }
}
