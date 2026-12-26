// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward.TransportSkinDescription
using System.Collections.Generic;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward
{
    public sealed class TransportSkinDescription : IIdentified
    {
        // PORTED_RVA: 0x473ab54
        public string Id { get; }

        // PORTED_RVA: 0x473ab5c
        public bool ButtonFreeStatus { get; }

        // PORTED_RVA: 0x473ab64
        public TransportSkinDescription(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", "");
            ButtonFreeStatus = descrNode.GetBool("button_free_status", false);
        }
    }
}
