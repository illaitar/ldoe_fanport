// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.Description.BuildingCollectionStatusDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization.Description
{
    public class BuildingCollectionStatusDescription : CollectionStatusDescription
    {
        // PORTED_RVA: 0x5d77c28
        public string LocationId { get; }

        // PORTED_RVA: 0x5d77c30
        public string BuildingId { get; }

        // PORTED_RVA: 0x5d77c38
        public BuildingCollectionStatusDescription(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            LocationId = descrNode.GetString("location_id", "");
            BuildingId = descrNode.GetString("building_id", "");
        }
    }
}
