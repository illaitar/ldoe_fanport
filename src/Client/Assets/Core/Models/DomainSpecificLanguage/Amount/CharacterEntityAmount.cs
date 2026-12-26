// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CharacterEntityAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CharacterEntityAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47cb280
        public IAmount Amount => _amount;

        // PORTED_RVA: 0x47cb288
        public CharacterEntityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("amount");
            _amount = FactoryManager.Factory.Build<IAmount>(node.GetString("type", string.Empty), node);
        }

        // PORTED_RVA: 0x47cb418
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return _amount.Generate(arguments.GetEntity("character"), arguments);
        }
    }
}
