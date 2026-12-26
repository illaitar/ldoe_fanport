// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.DummyFurnitureInitializer
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class DummyFurnitureInitializer : FurnitureInitializer<DummyBuilding, DummyBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1df50
        public DummyFurnitureInitializer(IEntity location, DummyBuilding furnitureModel, DummyBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1dfc0
        public override void Init()
        {
            foreach (string stackId in _furnitureLocationDescription.InventoryStackIds)
            {
                InventoryStackDescription stackDescription = global::Client.Models.References.References.Instance.InventoryStacks[stackId];
                Dictionary<string, object> initNode = new Dictionary<string, object>();
                _furnitureModel.Inventories.Add(FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stackId, stackDescription, initNode));
            }
            _furnitureModel.SetSkins(_furnitureLocationDescription.Skins);
            _furnitureModel.SetPose(_furnitureLocationDescription.Pose);
            _furnitureModel.SetGender(_furnitureLocationDescription.Gender);
        }
    }
}
