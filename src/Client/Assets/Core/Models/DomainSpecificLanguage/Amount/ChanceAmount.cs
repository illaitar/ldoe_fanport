// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ChanceAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ChanceAmount : Amount
    {
        private static readonly object _zero = 0;
        private static readonly object _one = 1;

        // PORTED_RVA: 0x47cadcc
        public IAmount Chance { get; }

        // PORTED_RVA: 0x47cadd4
        public IAmount Amount { get; }

        // PORTED_RVA: 0x47caddc
        public IAmount ElseAmount { get; }

        // PORTED_RVA: 0x47cade4
        public ChanceAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Chance = BuildTyped<IAmount>(descrNode.GetValue("chance", _zero));
            Amount = BuildTyped<IAmount>(descrNode.GetValue("amount", _one));
            ElseAmount = BuildTyped<IAmount>(descrNode.GetValue("else_amount", _zero));
        }

        // PORTED_RVA: 0x47cb060
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            double chance = Chance.Generate(entity, arguments);
            if (chance >= 1.0 || chance > UnityEngine.Random.value)
            {
                return Amount.Generate(entity, arguments);
            }
            return ElseAmount.Generate(entity, arguments);
        }
    }
}
