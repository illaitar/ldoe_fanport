// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description.ReputationBestRewardDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.Description
{
    public sealed class ReputationBestRewardDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x4f6b964
        public int Level { get; }

        // PORTED_RVA: 0x4f6b96c
        public int PositionInsideCompositeReward { get; }

        // PORTED_RVA: 0x4f6b974
        public bool IsSpecialReward { get; }

        // PORTED_RVA: 0x4f6b97c
        public ReputationBestRewardDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Level = descrNode.GetInt("level", 0);
            PositionInsideCompositeReward = descrNode.GetInt("position_inside_composite_reward", 0);
            IsSpecialReward = descrNode.GetBool("is_special_reward", false);
        }
    }
}
