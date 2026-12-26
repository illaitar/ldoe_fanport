// PORTED_CLASS: Assets.Core.Models.Location.InventoryStackInitData
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;

namespace Assets.Core.Models.Location
{
    public sealed class InventoryStackInitData
    {
        // PORTED_RVA: 0x5cf47d4
        public string StackId { get; }
        // PORTED_RVA: 0x5cf47dc
        public IReadOnlyDictionary<string, IAmount> Amounts { get; }
        // PORTED_RVA: 0x5cf47e4
        public float Probability { get; }

        // PORTED_RVA: 0x5cef570
        public InventoryStackInitData(string stackId, Dictionary<string, IAmount> amounts, float probability = 1f)
        {
            StackId = stackId;
            Amounts = amounts;
            Probability = probability;
        }
    }
}
