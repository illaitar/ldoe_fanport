// PORTED_CLASS: Assets.Core.Models.Effect.StackModifierEntry
using System.Collections.Generic;
using Assets.Core.Models.Resources.DynamicResource;
using Extensions;

namespace Assets.Core.Models.Effect
{
    public readonly struct StackModifierEntry
    {
        public readonly string ResourceId;
        public readonly DynamicResourceModifier Modifier;

        // PORTED_RVA: 0x5df4228
        public StackModifierEntry(IDictionary<string, object> node)
        {
            ResourceId = node.GetString("resource", string.Empty);
            Modifier = new DynamicResourceModifier(node);
        }
    }
}
