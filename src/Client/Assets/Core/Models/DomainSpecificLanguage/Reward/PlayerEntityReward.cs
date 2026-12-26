// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerEntityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerEntityReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x4709fa4
        public IReward Reward => _reward;

        // PORTED_RVA: 0x4709fac
        public PlayerEntityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x470a044
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return _reward.Award(entity.Context.Player, arguments);
        }

        // PORTED_RVA: 0x470a180
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "player";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
