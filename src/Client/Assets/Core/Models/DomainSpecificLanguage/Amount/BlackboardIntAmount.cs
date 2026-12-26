// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BlackboardIntAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class BlackboardIntAmount : Amount
    {
        private readonly string _key;

        // PORTED_RVA: 0x47c97c4
        public BlackboardIntAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x47c9850
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return ((CharacterModel)entity).Blackboard.GetValue<int>(_key);
        }
    }
}
