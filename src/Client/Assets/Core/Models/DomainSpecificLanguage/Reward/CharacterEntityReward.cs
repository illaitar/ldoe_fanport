// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CharacterEntityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CharacterEntityReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x46d8e18
        public IReward Reward => _reward;

        // PORTED_RVA: 0x46d8e20
        public CharacterEntityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46d8ebc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEntity character = arguments.GetEntity("character");
            return _reward.Award(character, arguments);
        }

        // PORTED_RVA: 0x46d9000
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "character";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
