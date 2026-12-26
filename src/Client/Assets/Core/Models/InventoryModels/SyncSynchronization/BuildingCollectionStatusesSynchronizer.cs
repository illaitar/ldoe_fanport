// PORTED_CLASS: Assets.Core.Models.InventoryModels.SyncSynchronization.BuildingCollectionStatusesSynchronizer
using System.Linq;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels.SyncSynchronization.Description;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.InventoryModels.SyncSynchronization
{
    public class BuildingCollectionStatusesSynchronizer : CollectionStatusesSynchronizer
    {
        // PORTED_RVA: 0x5d67884
        public BuildingCollectionStatusesSynchronizer(ISyncSynchronizerContext synchronizerContext)
            : base(synchronizerContext)
        {
        }

        // PORTED_RVA: 0x5d679b0
        public override bool Synchronize()
        {
            foreach (BuildingCollectionStatusDescription description in _syncDescription.BuildingCollectionStatusDescriptions)
            {
                if (_context.GlobalMap.TryGetLocation(description.LocationId, out LocationModel location))
                {
                    IFurnitureBuilding building = location.BuilderModel.Furnitures.FirstOrDefault(
                        furnitureBuilding => furnitureBuilding.Id == description.BuildingId);
                    if (building is CollectionFurnitureBuilding collectionBuilding)
                    {
                        Arguments.Arguments arguments = new Arguments.Arguments(_context.Arguments);
                        arguments.AddEntity("building", collectionBuilding);
                        SynchronizeCollection(collectionBuilding.Collection, description, arguments);
                    }
                }
            }
            return true;
        }
    }
}
