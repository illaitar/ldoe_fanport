// PORTED_CLASS: Assets.Core.Models.Location.CharactersCullingFilterDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class CharactersCullingFilterDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cee7cc
        public CharactersCullingDescription.Mode OverridenDepthMode { get; private set; }

        // PORTED_RVA: 0x5cee7dc
        public HashSet<string> AvatarIds { get; private set; }

        // PORTED_RVA: 0x5cee7ec
        public HashSet<string> AvatarTags { get; private set; }

        // PORTED_RVA: 0x5cee688
        public CharactersCullingFilterDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            OverridenDepthMode = descrNode.GetEnum<CharactersCullingDescription.Mode>("overriden_depth_mode", null).AssertIsTrue("Parameter 'overriden_depth_mode' must be specified");
            AvatarIds = descrNode.GetHashSetString("avatar_ids");
            AvatarTags = descrNode.GetHashSetString("avatar_tags");
        }
    }
}
