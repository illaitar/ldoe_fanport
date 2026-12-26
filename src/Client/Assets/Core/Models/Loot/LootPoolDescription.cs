// PORTED_CLASS: Assets.Core.Models.Loot.LootPoolDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Loot
{
    public sealed class LootPoolDescription : global::Assets.Core.Models.Description.Description
    {
        public const double DefaultStopBelow = 0.3d;

        // PORTED_RVA: 0x5cd93e4
        public IAmount Budget { get; }

        // PORTED_RVA: 0x5cd93ec
        public double StopBelow { get; }

        // PORTED_RVA: 0x5cd93f4
        public IReadOnlyDictionary<string, DropEntryDescription> Entries { get; }

        // PORTED_RVA: 0x5cd93fc
        public LootExtraBudgetDescription ExtraBudget { get; }

        // PORTED_RVA: 0x5cd9404
        public LootPoolDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Budget = BuildTypedDescription<IAmount>(descrNode.GetValue("budget", 0));
            StopBelow = descrNode.GetDouble("stop_below", DefaultStopBelow);
            Entries = DropEntryDescription.CreateEntries(descrNode.TryGetNode("entries"));
            IDictionary<string, object> extraBudgetNode = descrNode.TryGetNode("extra_budget", null);
            if (extraBudgetNode != null)
            {
                ExtraBudget = new LootExtraBudgetDescription(extraBudgetNode);
            }
        }
    }
}
