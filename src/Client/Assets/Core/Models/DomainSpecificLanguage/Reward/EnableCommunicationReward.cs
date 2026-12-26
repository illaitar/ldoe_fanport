// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EnableCommunicationReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building.BuildingCommunications;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EnableCommunicationReward : Reward
    {
        private readonly string _supply;
        private readonly bool _isConsumers;

        // PORTED_RVA: 0x46e81b8
        public EnableCommunicationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _supply = descrNode.GetString("supply", "");
            _isConsumers = descrNode.GetBool("is_consumers", true);
        }

        // PORTED_RVA: 0x46e8284
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            BuildingCommunications communications = entity.Get<BuildingCommunications>("communications");
            if (_isConsumers)
            {
                communications.EnableConsumersCommunication(_supply);
            }
            else
            {
                communications.EnableSourceCommunication(_supply);
            }
            return EmptyRewardResult.Instance;
        }
    }
}
