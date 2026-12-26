// PORTED_CLASS: Assets.Core.Models.Location.SiegeModeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class SiegeModeDescription
    {
        // PORTED_RVA: 0x5d13900
        public string Mode { get; }
        // PORTED_RVA: 0x5d13908
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5d13910
        public SiegeModeDescription(IDictionary<string, object> descrNode)
        {
            Mode = descrNode.GetString("mode", string.Empty);
            Requirement = global::Assets.Core.Models.Description.Description.BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
        }
    }
}
