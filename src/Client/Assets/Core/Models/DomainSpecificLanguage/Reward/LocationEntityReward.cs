// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationEntityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationEntityReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x4701c8c
        public IReward Reward => _reward;

        // PORTED_RVA: 0x4701c94
        public LocationEntityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x4701d2c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return _reward.Award(arguments.GetEntity("location"), arguments);
        }

        // PORTED_RVA: 0x4701e70
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "location";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
