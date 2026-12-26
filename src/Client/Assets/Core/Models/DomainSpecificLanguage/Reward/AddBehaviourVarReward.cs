// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddBehaviourVarReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddBehaviourVarReward : Reward
    {
        // PORTED_RVA: 0x46d03d8
        public string Key { get; }

        // PORTED_RVA: 0x46d03e0
        public IAmount Value { get; }

        // PORTED_RVA: 0x46d03e8
        public AddBehaviourVarReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            Value = BuildTypedDescription<IAmount>(descrNode.GetNode("value"));
        }

        // PORTED_RVA: 0x46d04d8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            CharacterModel character = (CharacterModel)entity;
            character.SetVar(Key, character.GetVar(Key) + Value.Generate(entity));
            return new EmptyRewardResult(Type);
        }
    }
}
