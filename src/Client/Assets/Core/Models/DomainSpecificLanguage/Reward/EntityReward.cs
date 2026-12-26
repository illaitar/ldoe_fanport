// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntityReward : Reward
    {
        private readonly IReward _reward;
        private readonly string _entityId;

        // PORTED_RVA: 0x46ea4b4
        public IReward Reward => _reward;

        // PORTED_RVA: 0x46ea294
        public EntityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _entityId = descrNode.GetString("entity_id", "");
        }

        // PORTED_RVA: 0x46ea384
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEntity target = arguments.GetEntity(_entityId);
            return _reward.Award(target, arguments);
        }
    }
}
