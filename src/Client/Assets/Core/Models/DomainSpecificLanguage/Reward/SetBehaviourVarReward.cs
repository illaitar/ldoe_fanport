// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetBehaviourVarReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class SetBehaviourVarReward : Reward
    {
        // PORTED_RVA: 0x4722860
        public string Key { get; }

        // PORTED_RVA: 0x4722868
        public IAmount Value { get; }

        // PORTED_RVA: 0x4722870
        public SetBehaviourVarReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Value = BuildTypedDescription<IAmount>(descrNode.GetNode("value"));
        }

        // PORTED_RVA: 0x4722960
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            double value = Value.Generate(character);
            character.SetVar(Key, value);
            return new EmptyRewardResult(Type);
        }
    }
}
