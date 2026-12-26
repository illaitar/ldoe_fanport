// PORTED_CLASS: Framework.Legacy.Resource.Limited.LimitedResource
using System;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Limited
{
    public class LimitedResource : Resource<ILimitedResourceDescription>
    {
        // PORTED_RVA: 0x8904914
        public LimitedResource(string id, IEntity entity, ILimitedResourceDescription description)
            : base(id, entity, description)
        {
        }

        public override long Amount
        {
            // PORTED_RVA: 0x8905658
            get
            {
                return _amount.Value;
            }
            // PORTED_RVA: 0x89056a0
            set
            {
                long oldAmount = _amount.Value;
                long newAmount = Math.Min(_description.Maximum, value);
                _amount.Value = newAmount;
                CallAmountChanged(oldAmount, newAmount);
            }
        }
    }
}
