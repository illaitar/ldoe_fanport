// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerEntityAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerEntityAmount : Amount
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x47deb78
        public PlayerEntityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", (object)0));
        }

        // PORTED_RVA: 0x47dece4
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity.Context.Player, arguments);
        }
    }
}
