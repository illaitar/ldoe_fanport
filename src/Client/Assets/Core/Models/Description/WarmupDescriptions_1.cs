// PORTED_CLASS: Assets.Core.Models.Description.WarmupDescriptions`1
using System.Collections.Generic;
using Client.Models.References;

namespace Assets.Core.Models.Description
{
    public class WarmupDescriptions<TBase> : Descriptions<TBase>, IWarmUpDescription where TBase : IWarmUpDescription
    {
        // PORTED_RVA: 0x7f46520
        public WarmupDescriptions(IDictionary<string, TBase> innerDescriptions) : base(innerDescriptions)
        {
        }

        // PORTED_RVA: 0x7f46534
        public void WarmUp(References references)
        {
            foreach (TBase item in Values)
            {
                item.WarmUp(references);
            }
        }
    }
}
