// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CharacterTransportReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Transport;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CharacterTransportReward : Reward
    {
        private IReward _reward;

        // PORTED_RVA: 0x46d9154
        public CharacterTransportReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46d91f0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            TransportModel transport = ((CharacterModel)entity).Transport;
            if (transport == null)
            {
                return new EmptyRewardResult(Type);
            }
            return _reward.Award(transport, arguments);
        }

        // PORTED_RVA: 0x46d9334
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            args["resource_source"] = "transport";
            return ((Reward)_reward).Validate(references, logFunc, args);
        }
    }
}
