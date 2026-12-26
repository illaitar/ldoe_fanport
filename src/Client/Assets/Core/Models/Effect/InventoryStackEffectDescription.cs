// PORTED_CLASS: Assets.Core.Models.Effect.InventoryStackEffectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public class InventoryStackEffectDescription : TickEffectDescription
    {
        // PORTED_RVA: 0x5df0064
        public HashSet<string> Stacks { get; }

        // PORTED_RVA: 0x5def560
        public InventoryStackEffectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stacks = descrNode.GetHashSetString("stacks");
        }
    }
}
