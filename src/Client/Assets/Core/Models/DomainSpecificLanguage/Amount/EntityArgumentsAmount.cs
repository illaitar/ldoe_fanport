// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.EntityArgumentsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class EntityArgumentsAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47cfefc
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47cff04
        public EntityArgumentsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
        }

        // PORTED_RVA: 0x47cff9c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return _amount.Generate(entity, entity.Context.Arguments);
        }
    }
}
