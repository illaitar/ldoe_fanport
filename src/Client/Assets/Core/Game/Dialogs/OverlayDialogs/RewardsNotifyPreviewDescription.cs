// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardsNotifyPreviewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class RewardsNotifyPreviewDescription
    {
        // PORTED_RVA: 0x4f183d4
        public string Caption { get; }

        // PORTED_RVA: 0x4f183dc
        public string Description { get; }

        // PORTED_RVA: 0x4f183e4
        public IReward Reward { get; }

        // PORTED_RVA: 0x4f183ec
        public RewardsNotifyPreviewDescription(IDictionary<string, object> descrNode)
        {
            Caption = descrNode.GetString("caption", "");
            Description = descrNode.GetString("description", "");
            IDictionary<string, object> node = descrNode.TryGetNode("reward");
            Reward = FactoryManager.Factory.Build<IReward>(node.GetString("type", ""), node);
        }
    }
}
