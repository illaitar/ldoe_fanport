// PORTED_CLASS: Assets.Core.Models.Loot.LootExtraBudgetDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Loot
{
    public sealed class LootExtraBudgetDescription
    {
        // PORTED_RVA: 0x5cd61c0
        public float Probability { get; }

        // PORTED_RVA: 0x5cd61c8
        public IAmount Budget { get; }

        // PORTED_RVA: 0x5cd61d0
        public IReadOnlyDictionary<string, DropEntryDescription> Entries { get; }

        // PORTED_RVA: 0x5cd61d8
        public LootExtraBudgetDescription(IDictionary<string, object> descrNode)
        {
            Probability = descrNode.GetFloat("probability", 0f);
            Budget = global::Assets.Core.Models.Description.Description.BuildTypedDescription<IAmount>(descrNode.GetValue("budget", 0));
            Entries = DropEntryDescription.CreateEntries(descrNode.TryGetNode("entries"));
        }
    }
}
