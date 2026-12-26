// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.BuilderItemUtils
using System.Linq;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Builder.Grade;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.InventoryModels;
using Extensions;
using Utils;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public static class BuilderItemUtils
    {
        // PORTED_RVA: 0x4cb80a0
        public static bool IsNewBuilderItemUnlocked(StructureView builderItemStructureView)
        {
            return LdoePlayerPrefs.GetInt(builderItemStructureView.Id + "_builder_clicked", 0) == 0;
        }

        // PORTED_RVA: 0x4cb813c
        public static void UnlockBuilderItem(StructureView builderItemStructureView)
        {
            LdoePlayerPrefs.SetInt(builderItemStructureView.Id + "_builder_clicked", 1);
        }

        // PORTED_RVA: 0x4cb81cc
        public static bool CheckBuilderRequirement(GameManager manager, StructureView builderItemStructureView)
        {
            return builderItemStructureView.BuilderRequirement.Check(manager.Player, manager.GetNewArgs());
        }

        // PORTED_RVA: 0x4cb82a0
        public static bool IsMaxBuilderItemsWasBuilt(GameManager manager, BuilderController builderController, IBuildingDescription buildingDescription)
        {
            bool requirementPassed = buildingDescription.MaxBuildingsOnLocationRequirement.Check(manager.Player, manager.GetNewArgs());
            if (!requirementPassed && buildingDescription is IFurnitureBuildingDescription furnitureDescription)
            {
                return builderController.LocationModel.BuilderModel.Furnitures.CountFurniture(furnitureDescription) >= furnitureDescription.MaxAmount.Generate(manager.Player, null);
            }
            return requirementPassed;
        }

        // PORTED_RVA: 0x4cb8634
        public static bool CheckPlayerHasBuilderItem(GameManager manager, IBuildingDescription buildingDescription, IInventories[] inventories = null)
        {
            if (inventories == null)
            {
                inventories = GetBuildingInventoryStacksPrice(buildingDescription)
                    .GetInventories(manager.Player)
                    .Select(inventoryContext => inventoryContext.Inventories)
                    .ToArray();
            }

            return inventories.Any(inventory => inventory.GetStacksById(buildingDescription.Id).Any());
        }

        // PORTED_RVA: 0x4cb8aac
        public static bool CheckPlayerHasResourcesToBuild(GameManager manager, IBuildingDescription buildingDescription, IInventoryStacksPrice inventoryStacksPrice = null)
        {
            if (inventoryStacksPrice == null)
            {
                inventoryStacksPrice = GetBuildingInventoryStacksPrice(buildingDescription);
            }
            return inventoryStacksPrice.Check(manager.Player, manager.GetNewArgs(), 1);
        }

        // PORTED_RVA: 0x4cb8894
        public static IInventoryStacksPrice GetBuildingInventoryStacksPrice(IBuildingDescription buildingDescription)
        {
            IPrice price = buildingDescription is IGradeDescription gradeDescription
                ? gradeDescription.InstantBuildPrice
                : buildingDescription.BuildPrice;

            if (price is IInventoryStacksPrice inventoryStacksPrice)
            {
                return inventoryStacksPrice;
            }

            if (price is BuildingPlacePrice buildingPlacePrice)
            {
                return buildingPlacePrice.CompositeStacksPrice;
            }

            return new InventoryStacksPrice(EmptyRaw.Default);
        }
    }
}
