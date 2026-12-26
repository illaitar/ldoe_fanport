// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ResourcePrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ResourcePrice : ResourcePriceBase
    {
        private readonly IntPrivate _amount;

        // PORTED_RVA: 0x4507c24
        public ResourcePrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = new IntPrivate(descrNode.GetInt("amount", 0));
        }

        // PORTED_RVA: 0x450d52c
        public override int GetAmountValue(IEntity entity, IArguments arguments = default)
        {
            return _amount.GetValue();
        }
    }
}
