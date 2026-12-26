// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.FreePrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class FreePrice : Price
    {
        // PORTED_RVA: 0x450850c
        public FreePrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4508510
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return true;
        }

        // PORTED_RVA: 0x4508518
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return new PaymentResult(true);
        }
    }
}
