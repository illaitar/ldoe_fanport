// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ExternalReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ExternalReward : Reward
    {
        private IReward _cachedReward;

        // PORTED_RVA: 0x46ecf00
        public string Id { get; }

        // PORTED_RVA: 0x46ecf08
        public ExternalReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Id = descrNode.GetString("id", string.Empty);
        }

        // PORTED_RVA: 0x46ecf98
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            return GetExternalReward(entity).Award(entity, arguments);
        }

        // PORTED_RVA: 0x46ed060
        private IReward GetExternalReward(IEntity entity)
        {
            if (_cachedReward != null)
            {
                return _cachedReward;
            }
            _cachedReward = entity.Context.References.Rewards[Id].Reward;
            return _cachedReward;
        }

        // PORTED_RVA: 0x46ed1d8
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(Id))
            {
                logFunc(this, "'id' field is empty");
                return false;
            }
            if (!references.Rewards.ContainsKey(Id))
            {
                logFunc(this, "Reward '" + Id + "' doesn't exist");
                return false;
            }
            return ((Reward)references.Rewards[Id].Reward).Validate(references, logFunc, args);
        }
    }
}
