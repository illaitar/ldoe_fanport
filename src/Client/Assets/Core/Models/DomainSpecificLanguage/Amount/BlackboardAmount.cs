// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BlackboardAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class BlackboardAmount : Amount
    {
        private readonly string _key;

        // PORTED_RVA: 0x47c96ac
        public BlackboardAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x47c9738
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return ((CharacterModel)entity).Blackboard.GetValue<double>(_key);
        }
    }
}
