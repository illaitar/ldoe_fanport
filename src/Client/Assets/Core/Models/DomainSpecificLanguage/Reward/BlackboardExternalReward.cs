// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.BlackboardExternalReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardContainer;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class BlackboardExternalReward : Reward
    {
        // PORTED_RVA: 0x473897c
        public string Key { get; }

        // PORTED_RVA: 0x4738984
        public string DefaultId { get; }

        // PORTED_RVA: 0x473898c
        public BlackboardExternalReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Key = descrNode.GetString("key", "");
            DefaultId = descrNode.GetString("default_id", "");
        }

        // PORTED_RVA: 0x4738a5c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            string rewardId = ResolveRewardId(arguments);
            if (!string.IsNullOrEmpty(rewardId) && entity.Context.References.Rewards.TryGetValue(rewardId, out IRewardContainer container))
            {
                return container.Reward.Award(entity, arguments);
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x4738c90
        private string ResolveRewardId(IArguments arguments)
        {
            IProducerContext producerContext = arguments?.Get<IProducerContext>("producer_context");
            if (producerContext != null)
            {
                string value = producerContext.Get<string>(Key);
                if (!string.IsNullOrEmpty(value))
                {
                    return value;
                }
                if (string.IsNullOrEmpty(DefaultId))
                {
                    return null;
                }
            }
            return DefaultId;
        }

        // PORTED_RVA: 0x4738e3c
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(Key))
            {
                logFunc(this, "'key' field is empty");
                return false;
            }
            if (string.IsNullOrEmpty(DefaultId))
            {
                return true;
            }
            if (!references.Rewards.ContainsKey(DefaultId))
            {
                logFunc(this, "Reward '" + DefaultId + "' doesn't exist");
                return false;
            }
            return ((Reward)references.Rewards[DefaultId].Reward).Validate(references, logFunc, args);
        }
    }
}
