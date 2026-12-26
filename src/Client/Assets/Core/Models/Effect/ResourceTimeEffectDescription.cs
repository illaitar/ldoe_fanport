// PORTED_CLASS: Assets.Core.Models.Effect.ResourceTimeEffectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class ResourceTimeEffectDescription : DynamicResourceEffectDescription
    {
        // PORTED_RVA: 0x5df0ebc
        public string ResourceId { get; }

        // PORTED_RVA: 0x5df0ec4
        public ResourceTimeEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourceId = descrNode.GetString("resource", "");
        }
    }
}
