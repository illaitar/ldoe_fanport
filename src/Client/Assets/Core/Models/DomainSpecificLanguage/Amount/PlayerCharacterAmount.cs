// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerCharacterAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerCharacterAmount : Amount, ISingleProxyAmount, IAmount, ITyped
    {
        private readonly IAmount _amount;

        public IAmount Amount
        {
            // PORTED_RVA: 0x47de004
            get => _amount;
        }

        // PORTED_RVA: 0x47de00c
        public PlayerCharacterAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> amountNode = descrNode.GetNode("amount");
            _amount = FactoryManager.Factory.Build<IAmount>(amountNode.GetString("type", string.Empty), amountNode);
        }

        // PORTED_RVA: 0x47de1a0
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity.Context.Player.Character, arguments);
        }
    }
}
