// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MaximumMoveBlendAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class MaximumMoveBlendAmount : Amount
    {
        private readonly IAmount _amount;

        public HashSet<string> Stats
        {
            // PORTED_RVA: 0x47d9cdc
            get;
        }

        public HashSet<string> States
        {
            // PORTED_RVA: 0x47d9ce4
            get;
        }

        // PORTED_RVA: 0x47d9cec
        public MaximumMoveBlendAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = BuildTyped<IAmount>(descrNode.GetNode("amount"));
            Stats = descrNode.GetHashSetString("stats");
            States = descrNode.GetHashSetString("states");
        }

        // PORTED_RVA: 0x47d9df8
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return _amount.Generate(entity, arguments);
        }
    }
}
