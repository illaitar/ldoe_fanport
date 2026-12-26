// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BuilderCategoriesViewBehaviourController
using Assets.Core.Game.Battle;
using Assets.Core.Models.Builder.BuilderCategories.Descriptions;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class BuilderCategoriesViewBehaviourController : LocationViewBehaviourControllerBase<BuilderViewBehaviourDescription, SimpleBehaviourViewContext>
    {
        private BattleUiContainer _battleUiContainer;
        private BuilderCategoriesLocationViewComponent _viewComponent;

        // PORTED_RVA: 0x5d26304
        public BuilderCategoriesViewBehaviourController(BuilderViewBehaviourDescription behaviourDescription, SimpleBehaviourViewContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d26364
        protected override void OnInit()
        {
            _battleUiContainer = BehaviourContext.BattleController.BattleUiController.Container;
            _viewComponent = BehaviourContext.BattleController.LocationModelView.GetLocationViewComponent<BuilderCategoriesLocationViewComponent>(BehaviourDescription.BuilderCategoriesComponentId);
        }

        // PORTED_RVA: 0x5d26424
        protected override void OnBehaviourInit()
        {
            BehaviourDescription.InitCategories(BehaviourContext.BattleController, _viewComponent);
            BehaviourDescription.UpdateBuildingFilterList(BehaviourContext.BattleController, _viewComponent);
        }

        // PORTED_RVA: 0x5d264a8
        protected override void Attach()
        {
            _viewComponent.CategoryAdded += OnCategoryAdded;
        }

        // PORTED_RVA: 0x5d265e4
        private void OnCategoryAdded(IBuilderCategoryDescription categoryDescription)
        {
            BehaviourDescription.AddCategoryController(_battleUiContainer, categoryDescription);
            BehaviourDescription.UpdateBuildingFilterList(BehaviourContext.BattleController, _viewComponent);
        }

        // PORTED_RVA: 0x5d26664
        protected override void Detach()
        {
            _viewComponent.CategoryAdded -= OnCategoryAdded;
        }

        // PORTED_RVA: 0x5d267a0
        protected override void OnDisposeBehaviour()
        {
        }

        // PORTED_RVA: 0x5d267a4
        protected override void OnDispose()
        {
            _viewComponent = null;
            _battleUiContainer = null;
        }
    }
}
