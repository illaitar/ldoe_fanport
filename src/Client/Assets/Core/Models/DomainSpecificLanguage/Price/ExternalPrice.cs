// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ExternalPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ExternalPrice : Price
    {
        // PORTED_RVA: 0x45081e0
        public string PriceId { get; }

        // PORTED_RVA: 0x45081e8
        public ExternalPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            PriceId = descrNode.GetString("id");
        }

        // PORTED_RVA: 0x4508274
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return GetExternalPrice().Check(entity, arguments, count);
        }

        // PORTED_RVA: 0x4508440
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return GetExternalPrice().Pay(entity, arguments, count);
        }

        // PORTED_RVA: 0x4508340
        public IPrice GetExternalPrice()
        {
            return References.Instance.Prices[PriceId].Price;
        }
    }
}
