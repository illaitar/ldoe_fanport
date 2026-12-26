// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.SupplyCategorySubsectionController
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public sealed class SupplyCategorySubsectionController : BaseCategorySubsectionController
    {
        private readonly SelectedBuilderCellLocationViewComponent _selectedViewComponent;

        // PORTED_RVA: 0x4cb3fb4
        public SupplyCategorySubsectionController(GameManager manager, BattleController battleController, ICategorySubsectionDescription categoryDescription, BuilderItemsSortedCollection categoryBuilderItemsData)
            : base(manager, battleController, categoryDescription, categoryBuilderItemsData)
        {
            SupplyCategorySubsection supplySubsection = (SupplyCategorySubsection)Description;
            _selectedViewComponent = battleController.LocationModelView.GetLocationViewComponent<SelectedBuilderCellLocationViewComponent>(supplySubsection.SupplySelectLocationComponentId);
        }

        // PORTED_RVA: 0x4cb4088
        protected override void OnActivate()
        {
            base.OnActivate();
            _selectedViewComponent.DraftChanged += OnDraftChanged;
        }

        // PORTED_RVA: 0x4cb4130
        private void OnDraftChanged(bool value)
        {
            if (!value)
            {
                SelectedBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4cb419c
        protected override void OnDeactivate()
        {
            _selectedViewComponent.DraftChanged -= OnDraftChanged;
        }
    }
}
