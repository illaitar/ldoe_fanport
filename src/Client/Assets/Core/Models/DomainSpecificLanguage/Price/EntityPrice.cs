// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.EntityPrice
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class EntityPrice : Price
    {
        private readonly IPrice _price;
        private readonly string _entityId;

        // PORTED_RVA: 0x4507c10
        public IPrice Price => _price;

        // PORTED_RVA: 0x4507c18
        public string EntityId => _entityId;

        // PORTED_RVA: 0x45078bc
        public EntityPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _price = BuildTyped<IPrice>(descrNode.GetNode("price"));
            _entityId = descrNode.GetString("entity_id");
        }

        // PORTED_RVA: 0x45079a8
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return _price.Check(arguments.GetEntity(_entityId), arguments, 1);
        }

        // PORTED_RVA: 0x4507adc
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            return _price.Pay(arguments.GetEntity(_entityId), arguments, 1);
        }
    }
}
