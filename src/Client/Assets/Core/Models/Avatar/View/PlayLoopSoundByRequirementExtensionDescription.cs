// PORTED_CLASS: Assets.Core.Models.Avatar.View.PlayLoopSoundByRequirementExtensionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class PlayLoopSoundByRequirementExtensionDescription : RequirementExtensionDescription
    {
        // PORTED_RVA: 0x5f411b4
        public string Sound { get; }

        // PORTED_RVA: 0x5f411bc
        public PlayLoopSoundByRequirementExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Sound = descrNode.GetString("sound", string.Empty);
        }
    }
}
