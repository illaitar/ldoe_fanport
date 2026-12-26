// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ArgumentAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ArgumentAmount : Amount
    {
        private readonly string _argument;

        // PORTED_RVA: 0x47c7f48
        public ArgumentAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _argument = descrNode.GetString("argument", string.Empty);
        }

        // PORTED_RVA: 0x47c7fd4
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return arguments.GetDouble(_argument);
        }
    }
}
