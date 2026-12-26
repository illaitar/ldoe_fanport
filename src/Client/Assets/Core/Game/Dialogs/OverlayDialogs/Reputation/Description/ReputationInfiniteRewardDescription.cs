// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationInfiniteRewardDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationInfiniteRewardDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6dcb4
        public IReward Reward { get; }

        // PORTED_RVA: 0x4f6dcbc
        public bool IsPremium { get; }

        // PORTED_RVA: 0x4f6d214
        public ReputationInfiniteRewardDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Reward = BuildTypedDescription<IReward>(descrNode.TryGetNode("reward"));
            IsPremium = descrNode.GetBool("is_premium", false);
        }
    }
}
