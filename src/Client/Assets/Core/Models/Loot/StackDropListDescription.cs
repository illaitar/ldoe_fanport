// PORTED_CLASS: Assets.Core.Models.Loot.StackDropListDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Loot
{
    public sealed class StackDropListDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cd9e18
        public IReadOnlyDictionary<string, DropEntryDescription> Entries { get; }

        // PORTED_RVA: 0x5cd9e20
        public StackDropListDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Entries = DropEntryDescription.CreateEntries(descrNode.TryGetNode("entries"));
        }
    }
}
