// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ConditionPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ConditionPrice : Price
    {
        // PORTED_RVA: 0x4507434
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x450743c
        public IPrice TruePrice { get; }

        // PORTED_RVA: 0x4507444
        public IPrice FalsePrice { get; }

        // PORTED_RVA: 0x450744c
        public ConditionPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Requirement = BuildTyped<IRequirement>(descrNode.GetNode("requirement"));
            TruePrice = BuildTyped<IPrice>(descrNode.GetNode("true_price"));
            FalsePrice = BuildTyped<IPrice>(descrNode.GetNode("false_price"));
        }

        // PORTED_RVA: 0x4507590
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            if (Requirement.Check(entity, arguments))
            {
                return TruePrice.Check(entity, arguments, count);
            }

            return FalsePrice.Check(entity, arguments, count);
        }

        // PORTED_RVA: 0x4507718
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return GetPrice(entity, arguments).Pay(entity, arguments, count);
        }

        // PORTED_RVA: 0x45077ec
        public IPrice GetPrice(IEntity entity, IArguments arguments = default)
        {
            if (!Requirement.Check(entity, arguments))
            {
                return FalsePrice;
            }

            return TruePrice;
        }
    }
}
