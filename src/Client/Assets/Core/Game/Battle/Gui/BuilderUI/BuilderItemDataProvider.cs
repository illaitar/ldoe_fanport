// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItemDataProvider
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public sealed class BuilderItemDataProvider
    {
        public readonly Selection<BaseBuilderItemController> SelectedBuilderItem;
        public readonly BuilderController BuilderController;
        public readonly string BuilderItemCachedObjectName;

        // PORTED_RVA: 0x4ca521c
        // PORTED_RVA: 0x4ca5224
        public SubsectionDataProvider SubsectionDataProvider { get; private set; }

        // PORTED_RVA: 0x4ca522c
        // PORTED_RVA: 0x4ca5234
        public IBuildingDescription BuildingDescription { get; private set; }

        // PORTED_RVA: 0x4ca523c
        // PORTED_RVA: 0x4ca5244
        public IInventoryStack InventoryStack { get; private set; }

        // PORTED_RVA: 0x4ca524c
        public BuilderItemDataProvider(
            Selection<BaseBuilderItemController> selectedBuilderItem,
            BuilderController builderController,
            string builderItemCachedObjectName,
            SubsectionDataProvider subsectionDataProvider)
        {
            SelectedBuilderItem = selectedBuilderItem;
            BuilderController = builderController;
            BuilderItemCachedObjectName = builderItemCachedObjectName;
            SubsectionDataProvider = subsectionDataProvider;
        }

        // PORTED_RVA: 0x4ca52c0
        public void SubstituteSubsectionDataProvider(SubsectionDataProvider subsectionDataProvider)
        {
            SubsectionDataProvider = subsectionDataProvider;
        }

        // PORTED_RVA: 0x4ca52c8
        public BuilderItemDataProvider WithBuildingDescription(IBuildingDescription buildingDescription)
        {
            BuildingDescription = buildingDescription;
            return this;
        }

        // PORTED_RVA: 0x4ca52e4
        public BuilderItemDataProvider WithInventoryStack(IInventoryStack stack)
        {
            InventoryStack = stack;
            return this;
        }

        // PORTED_RVA: 0x4ca5300
        public string GetBuilderItemId()
        {
            return BuildingDescription?.Id ?? InventoryStack?.Id ?? SubsectionDataProvider?.Description.Id;
        }
    }
}
