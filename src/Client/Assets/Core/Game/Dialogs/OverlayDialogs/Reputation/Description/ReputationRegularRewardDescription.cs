// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationRegularRewardDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationRegularRewardDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6dd04
        public IReward Reward { get; }

        // PORTED_RVA: 0x4f6dd0c
        public bool IsBigReward { get; }

        // PORTED_RVA: 0x4f6dd14
        public bool IsPremium { get; }

        // PORTED_RVA: 0x4f6d6d4
        public ReputationRegularRewardDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            IsBigReward = descrNode.GetBool("is_big_reward", false);
            IsPremium = descrNode.GetBool("is_premium", false);
        }
    }
}
