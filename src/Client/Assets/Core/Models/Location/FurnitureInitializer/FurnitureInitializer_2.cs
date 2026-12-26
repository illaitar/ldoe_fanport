// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.FurnitureInitializer`2
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Loot;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public abstract class FurnitureInitializer<TFurnitureModel, TFurnitureLocationDescription> : IFurnitureInitializer, ILootFillTarget
        where TFurnitureModel : IFurnitureBuilding
        where TFurnitureLocationDescription : IBuildingFurnitureLocationDescription
    {
        protected readonly IEntity _location;
        protected readonly TFurnitureModel _furnitureModel;
        protected readonly TFurnitureLocationDescription _furnitureLocationDescription;

        // PORTED_RVA: 0x6bdde8c
        protected FurnitureInitializer(IEntity location, TFurnitureModel furnitureModel, TFurnitureLocationDescription furnitureLocationDescription)
        {
            _location = location;
            _furnitureModel = furnitureModel;
            _furnitureLocationDescription = furnitureLocationDescription;
        }

        public abstract void Init();

        // PORTED_RVA: 0x6bddeec
        protected int PlaceSeed(string channel)
        {
            return PlaceSeed(channel, null);
        }

        // PORTED_RVA: 0x6bddef4
        protected int PlaceSeed(string channel, string channelTail)
        {
            int locationSeed = _location is LocationModel locationModel ? locationModel.Seed : 0;
            return SeedHash.OfPlace(channel, channelTail, locationSeed, _furnitureModel.X, _furnitureModel.Y);
        }

        // PORTED_RVA: 0x6bde06c
        protected void FillFromLootPool(IInventories inventories, string poolId, string channelTail)
        {
            if (!string.IsNullOrEmpty(poolId) && global::Client.Models.References.References.Instance.LootPools.TryGetValue(poolId, out LootPoolDescription pool))
            {
                int placeSeed = PlaceSeed(poolId, channelTail);
                if (!LootFillDeferral.TryDefer(this, inventories, pool, channelTail, placeSeed))
                {
                    FillLoot(inventories, pool, channelTail, placeSeed, double.NaN);
                }
            }
        }

        // PORTED_RVA: 0x6bde184
        void ILootFillTarget.FillLoot(IInventories inventories, LootPoolDescription pool, string channelTail, int placeSeed, double quantile)
        {
            FillLoot(inventories, pool, channelTail, placeSeed, quantile);
        }

        // PORTED_RVA: 0x6bde188
        private void FillLoot(IInventories inventories, LootPoolDescription pool, string channelTail, int placeSeed, double quantile)
        {
            IArguments arguments = _location is LocationModel locationModel ? locationModel.Arguments : null;
            LootPoolFill.Apply(inventories, pool, global::Client.Models.References.References.Instance, placeSeed, _location, arguments, quantile);
        }
    }
}
