// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationLootReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationLootReward : Reward
    {
        private readonly IReward _reward;

        // PORTED_RVA: 0x4702468
        public LocationLootReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x4702500
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (LootObjectModel lootObject in ((LocationModel)entity).LootObjects)
            {
                _reward.Award(lootObject, arguments);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
