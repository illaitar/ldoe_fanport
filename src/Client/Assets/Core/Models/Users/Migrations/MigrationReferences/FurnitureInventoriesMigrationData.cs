// PORTED_CLASS: Assets.Core.Models.Users.Migrations.MigrationReferences.FurnitureInventoriesMigrationData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.MigrationReferences
{
    public class FurnitureInventoriesMigrationData : BaseMigrationData
    {
        private readonly HashSet<string> _containerFurnitures;
        private readonly HashSet<string> _workbenchFurnitures;

        // PORTED_RVA: 0x604a860
        public FurnitureInventoriesMigrationData(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _containerFurnitures = descrNode.GetHashSetString("container_furnitures");
            _workbenchFurnitures = descrNode.GetHashSetString("workbench_furnitures");
        }

        // PORTED_RVA: 0x604a91c
        public bool IsContainer(string furnitureId)
        {
            return _containerFurnitures.Contains(furnitureId);
        }

        // PORTED_RVA: 0x604a974
        public bool IsWorkbench(string furnitureId)
        {
            return _workbenchFurnitures.Contains(furnitureId);
        }
    }
}
