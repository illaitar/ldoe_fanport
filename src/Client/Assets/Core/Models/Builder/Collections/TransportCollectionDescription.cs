// PORTED_CLASS: Assets.Core.Models.Builder.Collections.TransportCollectionDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Collections
{
    public class TransportCollectionDescription : BuildingCollectionDescription
    {
        // PORTED_RVA: 0x5edf798
        public string TransportId { get; }

        // PORTED_RVA: 0x5edf7a0
        public TransportCollectionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            TransportId = descrNode.GetString("transport", string.Empty);
        }
    }
}
