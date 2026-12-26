// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerTransportReward : Reward
    {
        private readonly IReward _reward;
        private readonly string _transport;

        // PORTED_RVA: 0x470b3d4
        public PlayerTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            _transport = descrNode.GetString("transport", "motorcycle");
        }

        // PORTED_RVA: 0x470b4c0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            TransportModel transport = entity.Get<TransportModels>("transport").Get<TransportModel>(_transport);
            return _reward.Award(transport, arguments);
        }

        // PORTED_RVA: 0x470b650
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "transport";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
