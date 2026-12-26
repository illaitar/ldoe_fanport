// PORTED_CLASS: Assets.Core.Models.Resources.ReadonlyResource
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Resources.Description;
using Extensions;

namespace Assets.Core.Models.Resources
{
    public class ReadonlyResource : Resource<ReadonlyResourceDescription>
    {
        private readonly DoublePrivate _amountValue;

        // PORTED_RVA: 0x5c32838
        public override bool IsDefault => _amountValue.GetValue() == 0.0 && AddedAmount == 0.0;

        // PORTED_RVA: 0x5c328ac
        public ReadonlyResource(string id, ReadonlyResourceDescription description, IDictionary<string, object> initNode, IEntity entity)
            : base(id, description, initNode, entity)
        {
            _amountValue = new DoublePrivate(initNode.GetDouble("amount", 0.0));
        }

        // PORTED_RVA: 0x5c3299c
        protected override void InnerSetAmount(double value)
        {
        }

        // PORTED_RVA: 0x5c329a0
        public override double GetAmount()
        {
            return _amountValue.GetValue();
        }

        // PORTED_RVA: 0x5c329b8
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
