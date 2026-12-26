// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards.VirtualRewardViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.VirtualRewards
{
    public sealed class VirtualRewardViewDescription : Description.Description
    {
        // PORTED_RVA: 0x4739a8c
        public string Icon { get; }

        // PORTED_RVA: 0x4739a94
        public string Name { get; }

        // PORTED_RVA: 0x4739a9c
        public string Description { get; }

        // PORTED_RVA: 0x4739aa4
        public VirtualRewardViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", "");
            Name = descrNode.GetString("name", "");
            Description = descrNode.GetString("description", "");
        }
    }
}
