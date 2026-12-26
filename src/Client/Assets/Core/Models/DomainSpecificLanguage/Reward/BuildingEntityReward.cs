// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.BuildingEntityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class BuildingEntityReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x46d7f00
        public IReward Reward => _reward;

        // PORTED_RVA: 0x46d7d20
        public BuildingEntityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46d7dbc
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEntity building = arguments.GetEntity("building");
            return _reward.Award(building, arguments);
        }
    }
}
