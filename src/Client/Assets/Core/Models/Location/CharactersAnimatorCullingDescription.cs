// PORTED_CLASS: Assets.Core.Models.Location.CharactersAnimatorCullingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class CharactersAnimatorCullingDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cee1a0
        public bool Enabled { get; }

        // PORTED_RVA: 0x5cee1a8
        public float BoundsPadding { get; }

        // PORTED_RVA: 0x5cee1b0
        public CharactersAnimatorCullingDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Enabled = descrNode.GetBool("enabled", true);
            BoundsPadding = descrNode.GetFloat("bounds_padding", 0.5f);
        }
    }
}
