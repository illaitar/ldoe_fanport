// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ResourceAmountPrice
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ResourceAmountPrice : ResourcePriceBase
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x450d26c
        public ResourceAmountPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x450d458
        public override int GetAmountValue(IEntity entity, IArguments arguments = default)
        {
            return (int)_amount.Generate(entity, arguments);
        }
    }
}
