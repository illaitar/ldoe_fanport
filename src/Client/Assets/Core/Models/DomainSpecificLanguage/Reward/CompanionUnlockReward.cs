// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompanionUnlockReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompanionUnlockReward : Reward
    {
        private readonly string _companion;
        private readonly string _analyticsSource;

        // PORTED_RVA: 0x46cf268
        public CompanionUnlockReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _companion = descrNode.GetString("companion", "");
            _analyticsSource = descrNode.GetString("analytics_source", "");
        }

        // PORTED_RVA: 0x46cf338
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Companions.Unlock(_companion, _analyticsSource);
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46cf430
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!string.IsNullOrEmpty(_companion) && references.Companions.CanResolve(_companion))
            {
                return true;
            }
            logFunc(this, "unknown companion '" + _companion + "'");
            return false;
        }
    }
}
