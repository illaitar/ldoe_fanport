// PORTED_CLASS: Assets.Core.Models.StackToResourceConverters.SimpleStackToResourceCost
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.StackToResourceConverters
{
    public class SimpleStackToResourceCost : TypedDescription, IStackToResourceCost, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly float _amount;

        // PORTED_RVA: 0x5bc6470
        public SimpleStackToResourceCost(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _amount = descrNode.GetFloat("amount");
        }

        // PORTED_RVA: 0x5bc64ec
        public double GetAmount(IEntity entity, int itemsCount)
        {
            return _amount * itemsCount;
        }
    }
}
