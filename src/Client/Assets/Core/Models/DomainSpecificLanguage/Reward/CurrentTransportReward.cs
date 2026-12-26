// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CurrentTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CurrentTransportReward : Reward
    {
        private readonly IReward _reward;
        private readonly string _transportId;

        // PORTED_RVA: 0x46e2ac8
        public CurrentTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _transportId = descrNode.GetString("transport_id", "motorcycle");
        }

        // PORTED_RVA: 0x46e2bb8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            TransportModel transport = entity.Get<TransportModels>("transport").Get<TransportModel>(_transportId);
            return _reward.Award(transport, arguments);
        }
    }
}
