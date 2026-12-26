// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Exchange.StackForExchange
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.Resources;

namespace Assets.Core.Game.Dialogs.Inventory.Exchange
{
    public class StackForExchange
    {
        // PORTED_RVA: 0x50d5048
        // PORTED_RVA: 0x50d5050
        public string StackId { get; private set; }

        // PORTED_RVA: 0x50d5058
        // PORTED_RVA: 0x50d5060
        public LimitedResource MaxAmountResource { get; private set; }

        // PORTED_RVA: 0x50d5068
        // PORTED_RVA: 0x50d5070
        public bool IsUnlimited { get; private set; }

        // PORTED_RVA: 0x50d5078
        public StackForExchange(IResourceCollection resources, StackForExchangeDescription description)
        {
            StackId = description.Stack;
            IsUnlimited = description.IsUnlimited;
            if (!IsUnlimited)
            {
                MaxAmountResource = resources.Get<LimitedResource>(description.MaxAmountResource);
            }
        }

        // PORTED_RVA: 0x50d5190
        public StackForExchange(string stackId, LimitedResource maxAmountResource)
        {
            StackId = stackId;
            MaxAmountResource = maxAmountResource;
            IsUnlimited = MaxAmountResource == null;
        }
    }
}
