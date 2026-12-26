// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.CompositePrice
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class CompositePrice : Price
    {
        // PORTED_RVA: 0x4506878
        public IList<IPrice> Prices { get; private set; }

        // PORTED_RVA: 0x4506888
        public CompositePrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Prices = new List<IPrice>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("prices"))
            {
                Prices.Add(FactoryManager.Factory.Build<IPrice>(node.GetString("type"), node));
            }
        }

        // PORTED_RVA: 0x4506d60
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            foreach (IPrice price in Prices)
            {
                if (!price.Check(entity, arguments, count))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x45070ac
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            bool flag = true;
            foreach (IPrice price in Prices)
            {
                flag &= price.Pay(entity, arguments, count).Success;
            }

            return new PaymentResult(flag);
        }
    }
}
