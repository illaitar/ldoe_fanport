// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.BuildingPlacePrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public sealed class BuildingPlacePrice : Price
    {
        // PORTED_RVA: 0x45057b0
        public IInventoryStacksPrice StackPrice { get; }

        // PORTED_RVA: 0x45057b8
        public IInventoryStacksPrice CompositeStacksPrice { get; }

        // PORTED_RVA: 0x45057c0
        public BuildingPlacePrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            StackPrice = (IInventoryStacksPrice)BuildTyped<IPrice>(descrNode.GetNode("stack_price"));
            CompositeStacksPrice = (IInventoryStacksPrice)BuildTyped<IPrice>(descrNode.GetNode("composite_stacks_price"));
        }

        // PORTED_RVA: 0x4505954
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            if (!StackPrice.Check(entity, arguments))
            {
                return CompositeStacksPrice.Check(entity, arguments);
            }

            return true;
        }

        // PORTED_RVA: 0x4505a9c
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            if (StackPrice.Check(entity, arguments))
            {
                return new PaymentResult(StackPrice.Pay(entity, arguments).Success, PaymentSource.BuildingItem);
            }

            return new PaymentResult(CompositeStacksPrice.Pay(entity, arguments).Success, PaymentSource.Stacks);
        }
    }
}
