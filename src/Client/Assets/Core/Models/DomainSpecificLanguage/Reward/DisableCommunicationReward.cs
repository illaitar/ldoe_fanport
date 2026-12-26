// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DisableCommunicationReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building.BuildingCommunications;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DisableCommunicationReward : Reward
    {
        private readonly string _supply;
        private readonly bool _isConsumers;

        // PORTED_RVA: 0x46e59a8
        public DisableCommunicationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _supply = descrNode.GetString("supply", "");
            _isConsumers = descrNode.GetBool("is_consumers", true);
        }

        // PORTED_RVA: 0x46e5a74
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IBuildingCommunications communications = entity.Get<IBuildingCommunications>("communications");
            if (_isConsumers)
            {
                communications.DisableConsumersCommunication(_supply);
            }
            else
            {
                communications.DisableSourceCommunication(_supply);
            }
            return EmptyRewardResult.Instance;
        }
    }
}
