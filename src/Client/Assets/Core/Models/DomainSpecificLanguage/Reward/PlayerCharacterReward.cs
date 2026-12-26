// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerCharacterReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerCharacterReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x4709c70
        public IReward InnerReward => _reward;

        // PORTED_RVA: 0x4709c78
        public PlayerCharacterReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x4709d10
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return _reward.Award(entity.Context.Player.Character, arguments);
        }

        // PORTED_RVA: 0x4709e50
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "character";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
