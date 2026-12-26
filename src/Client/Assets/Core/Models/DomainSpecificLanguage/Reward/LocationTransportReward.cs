// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationTransportReward : Reward
    {
        private readonly string _transportId;
        private readonly IReward _reward;

        // PORTED_RVA: 0x4703324
        public LocationTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _transportId = descrNode.GetString("transport_id", "");
        }

        // PORTED_RVA: 0x4703410
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            foreach (TransportModel transport in entity.Context.Location.LocationTransports)
            {
                if (transport.Id == _transportId)
                {
                    return _reward.Award(transport, arguments);
                }
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x47037fc
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "transport";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
