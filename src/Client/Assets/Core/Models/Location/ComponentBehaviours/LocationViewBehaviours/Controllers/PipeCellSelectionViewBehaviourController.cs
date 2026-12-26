// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.PipeCellSelectionViewBehaviourController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers.BehaviourViewContext;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers
{
    public class PipeCellSelectionViewBehaviourController : ActivatedLocationViewBehaviourControllerBase<PipeBuilderCellSelectionBehaviourViewDescription, SimpleBehaviourViewContext>
    {
        private SelectedBuilderCellLocationViewComponent _selectedCellComponent;

        // PORTED_RVA: 0x5d278a4
        public PipeCellSelectionViewBehaviourController(PipeBuilderCellSelectionBehaviourViewDescription behaviourDescription, SimpleBehaviourViewContext context)
            : base(behaviourDescription, context)
        {
        }

        // PORTED_RVA: 0x5d27904
        protected override void OnInit()
        {
            _selectedCellComponent = BehaviourDescription.GetSelectedCellComponent(BehaviourContext.BattleController.LocationModelView);
        }

        // PORTED_RVA: 0x5d2797c
        protected override void OnActivated()
        {
        }

        // PORTED_RVA: 0x5d27980
        protected override void OnActivateAttach()
        {
            TouchController.OnSimpleTap += OnSimpleTap;
            BehaviourContext.BattleController.BuilderController.BuilderItemSelected += OnBuilderItemSelected;
        }

        // PORTED_RVA: 0x5d27aa0
        protected override void OnDeactivateDetach()
        {
            TouchController.OnSimpleTap -= OnSimpleTap;
            if (BehaviourContext.BattleController != null)
            {
                BehaviourContext.BattleController.BuilderController.BuilderItemSelected -= OnBuilderItemSelected;
            }
        }

        // PORTED_RVA: 0x5d27c14
        protected override void OnDeactivated()
        {
        }

        // PORTED_RVA: 0x5d27c18
        protected override void OnDispose()
        {
            if (_selectedCellComponent != null)
            {
                if (_selectedCellComponent.IsSelected)
                {
                    _selectedCellComponent.ClearSelected();
                }
                _selectedCellComponent = null;
            }
        }

        // PORTED_RVA: 0x5d27cd4
        protected override IEnumerable<ILocationBehaviourActivationRule> GetRules()
        {
            yield return new BuilderModeActivatorRule(BehaviourContext.BattleController, BehaviourDescription.SupplyViewStateId);
        }

        // PORTED_RVA: 0x5d27d88
        private void OnSimpleTap(TouchControllerGesture gesture)
        {
            BehaviourDescription.OnSimpleTap(BehaviourContext.BattleController, gesture, _selectedCellComponent);
        }

        // PORTED_RVA: 0x5d27e10
        private void OnBuilderItemSelected(BuilderSelector selector)
        {
            BehaviourDescription.OnBuilderItemSelected(BehaviourContext.BattleController.BuilderController, _selectedCellComponent, selector);
        }
    }
}
