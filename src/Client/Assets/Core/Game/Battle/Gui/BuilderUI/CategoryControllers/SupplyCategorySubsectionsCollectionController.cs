// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.SupplyCategorySubsectionsCollectionController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class SupplyCategorySubsectionsCollectionController : BaseCategorySubsectionsCollectionController
    {
        private readonly BuilderModeLocationComponentView _builderViewComponent;

        // PORTED_RVA: 0x4cb422c
        public SupplyCategorySubsectionsCollectionController(GameManager manager, BattleController battleController, IList<ICategorySubsectionDescription> subsectionDescriptions, BuilderItemsSortedCollection categoryBuilderItemsData)
            : base(manager, battleController, subsectionDescriptions, categoryBuilderItemsData)
        {
            _builderViewComponent = battleController.LocationModelView.GetLocationViewComponent<BuilderModeLocationComponentView>("builder_mode_component");
        }

        // PORTED_RVA: 0x4cb42e0
        protected override void OnActivate()
        {
            base.OnActivate();
            SelectedSubsection.Selected += OnSelectedSubsectionChanged;
        }

        // PORTED_RVA: 0x4cb438c
        private void OnSelectedSubsectionChanged(Selection<ICategorySubsectionController> self, ICategorySubsectionController oldItem, ICategorySubsectionController newItem)
        {
            SupplyViewState viewState = newItem != null && newItem.Description is SupplyCategorySubsection supplySubsection
                ? supplySubsection.GetViewState()
                : SupplyViewState.None;
            ChangeViewState(viewState);
        }

        // PORTED_RVA: 0x4cb4490
        private void ChangeViewState(SupplyViewState viewState)
        {
            _builderViewComponent.SupplyViewState = viewState;
        }

        // PORTED_RVA: 0x4cb44a8
        protected override void OnDeactivate()
        {
            base.OnDeactivate();
            SelectedSubsection.Selected -= OnSelectedSubsectionChanged;
        }
    }
}
