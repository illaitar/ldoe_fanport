// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.EntityAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class EntityAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;
        private readonly string _entityId;

        // PORTED_RVA: 0x47cfc00
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47cfc08
        public EntityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _entityId = descrNode.GetString("entity_id", string.Empty);
            IDictionary<string, object> node = descrNode.GetNode("amount");
            _amount = FactoryManager.Factory.Build<IAmount>(node.GetString("type", string.Empty), node);
        }

        // PORTED_RVA: 0x47cfdd0
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return _amount.Generate(arguments.GetEntity(_entityId), arguments);
        }
    }
}
