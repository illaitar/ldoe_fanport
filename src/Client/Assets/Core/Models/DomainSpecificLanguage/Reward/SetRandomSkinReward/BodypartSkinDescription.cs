// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward.BodypartSkinDescription
using System.Collections.Generic;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.SetRandomSkinReward
{
    public sealed class BodypartSkinDescription : IIdentified
    {
        // PORTED_RVA: 0x4739bbc
        public string Id { get; }

        // PORTED_RVA: 0x4739bc4
        public BodypartSkinDescription(IDictionary<string, object> descrNode)
        {
            Id = descrNode.GetString("id", "");
        }
    }
}
