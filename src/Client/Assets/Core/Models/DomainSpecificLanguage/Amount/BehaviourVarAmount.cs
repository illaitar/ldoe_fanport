// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.BehaviourVarAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class BehaviourVarAmount : Amount
    {
        // PORTED_RVA: 0x47c94a8
        public string Key { get; }

        // PORTED_RVA: 0x47c94b0
        public BehaviourVarAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", string.Empty);
        }

        // PORTED_RVA: 0x47c953c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            return ((CharacterModel)entity).GetVar(Key);
        }
    }
}
