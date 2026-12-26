// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.Description.PlayerCollectionStatusDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.Description
{
    public class PlayerCollectionStatusDescription : CollectionStatusDescription
    {
        // PORTED_RVA: 0x5d78008
        public string CollectionId { get; }

        // PORTED_RVA: 0x5d78010
        public PlayerCollectionStatusDescription(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            CollectionId = descrNode.GetString("collection_id", "");
        }
    }
}
