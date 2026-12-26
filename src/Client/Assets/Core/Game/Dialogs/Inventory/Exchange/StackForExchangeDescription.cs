// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchangeDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public struct StackForExchangeDescription
    {
        // PORTED_RVA: 0x50d51e8
        public string Stack { get; }
        // PORTED_RVA: 0x50d51f0
        public string MaxAmountResource { get; }
        // PORTED_RVA: 0x50d51f8
        public bool IsUnlimited { get; }

        // PORTED_RVA: 0x50d5200
        public StackForExchangeDescription(IDictionary<string, object> descrNode)
        {
            Stack = descrNode.GetString("stack");
            MaxAmountResource = descrNode.GetString("max_amount_resource");
            IsUnlimited = string.IsNullOrEmpty(MaxAmountResource);
        }

        // PORTED_RVA: 0x50d52b4
        public StackForExchangeDescription(string stack, string maxAmountResource = null)
        {
            Stack = stack;
            MaxAmountResource = maxAmountResource;
            IsUnlimited = string.IsNullOrEmpty(MaxAmountResource);
        }
    }
}
