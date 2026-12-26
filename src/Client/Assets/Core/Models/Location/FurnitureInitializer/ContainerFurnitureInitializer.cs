// PORTED_CLASS: Assets.Core.Models.Location.FurnitureInitializer.ContainerFurnitureInitializer
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Kefir.Runtime.Utility;

namespace Assets.Core.Models.Location.FurnitureInitializer
{
    public class ContainerFurnitureInitializer : FurnitureInitializer<IContainerFurnitureBuilding, ContainerBuildingFurnitureLocationDescription>
    {
        // PORTED_RVA: 0x5d1d154
        public ContainerFurnitureInitializer(IEntity location, IContainerFurnitureBuilding furnitureModel, ContainerBuildingFurnitureLocationDescription furnitureLocationDescription)
            : base(location, furnitureModel, furnitureLocationDescription)
        {
        }

        // PORTED_RVA: 0x5d1d1c4
        public override void Init()
        {
            IInventories inventories = _furnitureModel.Inventories;
            IReadOnlyList<InventoryStackInitData> stacks = _furnitureLocationDescription.Stacks;
            if (stacks.Count > 0)
            {
                int seed = PlaceSeed(_furnitureLocationDescription.Id);
                Random random = new Random(seed);
                using (new RandomScope(seed))
                {
                    foreach (InventoryStackInitData stack in stacks)
                    {
                        if (random.NextDouble() <= stack.Probability && !string.IsNullOrEmpty(stack.StackId))
                        {
                            InventoryStackDescription stackDescription = global::Client.Models.References.References.Instance.InventoryStacks[stack.StackId];
                            Dictionary<string, object> amounts = new Dictionary<string, object>(stack.Amounts.Count);
                            foreach (KeyValuePair<string, IAmount> kvp in stack.Amounts)
                            {
                                amounts.Add(kvp.Key, kvp.Value.Generate(_location));
                            }
                            inventories.Add(FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stack.StackId, stackDescription, amounts));
                        }
                    }
                }
            }
            _furnitureModel.InitColor(_furnitureLocationDescription);
            FillFromLootPool(inventories, _furnitureLocationDescription.LootPool, null);
        }
    }
}
