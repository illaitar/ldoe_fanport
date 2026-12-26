// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerSetGlobalMapCurrentTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerSetGlobalMapCurrentTransportReward : Reward
    {
        private readonly string _transportId;

        // PORTED_RVA: 0x470ad38
        public PlayerSetGlobalMapCurrentTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _transportId = descrNode.GetString("transport_id", "motorcycle");
        }

        // PORTED_RVA: 0x470adc4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            TransportModel transport = entity.Get<TransportModels>("transport").Get<TransportModel>(_transportId);
            transport.Ride();
            entity.Context.Player.Transport.SetCurrent(transport);
            return new EmptyRewardResult(Type);
        }
    }
}
