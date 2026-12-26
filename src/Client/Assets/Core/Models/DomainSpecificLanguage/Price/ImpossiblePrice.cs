// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ImpossiblePrice
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ImpossiblePrice : Price
    {
        // PORTED_RVA: 0x4508ca4
        public ImpossiblePrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4508ca8
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return false;
        }

        // PORTED_RVA: 0x4508cb0
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            throw new Exception();
        }
    }
}
