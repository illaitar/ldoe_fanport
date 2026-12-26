// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationSpecialRewardDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationSpecialRewardDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6dd1c
        public IReward Reward { get; }

        // PORTED_RVA: 0x4f6dd24
        public string Quest { get; }

        // PORTED_RVA: 0x4f6dd2c
        public ILabel CommentTerm { get; }

        // PORTED_RVA: 0x4f6dd34
        public bool BeforeRegularRewards { get; }

        // PORTED_RVA: 0x4f6d7f4
        public ReputationSpecialRewardDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            Quest = descrNode.GetString("quest", string.Empty);
            CommentTerm = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("comment_term"));
            BeforeRegularRewards = descrNode.GetBool("before_regular_rewards", false);
        }
    }
}
