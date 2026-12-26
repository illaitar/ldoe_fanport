// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.PipeBuilderCellSelectionBehaviourViewDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Touch;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public class PipeBuilderCellSelectionBehaviourViewDescription : LocationBehaviourViewDescriptionBase
    {
        private readonly string _selectedBuilderCellComponentId;

        // PORTED_RVA: 0x5d20944
        public string SupplyViewStateId { get; }

        // PORTED_RVA: 0x5d2094c
        public PipeBuilderCellSelectionBehaviourViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _selectedBuilderCellComponentId = descrNode.GetString("vcid_selected_builder_cell", string.Empty);
            SupplyViewStateId = descrNode.GetString("supply_view_state_id", string.Empty);
        }

        // PORTED_RVA: 0x5d20a24
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield return _selectedBuilderCellComponentId;
        }

        // PORTED_RVA: 0x5d20ad8
        public SelectedBuilderCellLocationViewComponent GetSelectedCellComponent(LocationModelView locationView)
        {
            return locationView.GetLocationViewComponent<SelectedBuilderCellLocationViewComponent>(_selectedBuilderCellComponentId);
        }

        // PORTED_RVA: 0x5d20b30
        public void OnSimpleTap(BattleController battleController, TouchControllerGesture gesture, SelectedBuilderCellLocationViewComponent component)
        {
            if (TouchController.IsFingerOverUIElement(gesture.FingerId))
            {
                return;
            }
            if (!component.Enabled)
            {
                return;
            }
            if (battleController.BuilderController.HasDraft)
            {
                return;
            }
            if (battleController.BuilderController.HasMovedStructure)
            {
                return;
            }
            int cellIndex = LBViewHelper.ScreenPositionToCellIndex(battleController.BuilderController, battleController.Location.Description, gesture.Position);
            if (cellIndex >= 0)
            {
                component.SetSelected(component.SelectedCell, cellIndex);
            }
        }

        // PORTED_RVA: 0x5d20c5c
        public void OnBuilderItemSelected(BuilderController builderController, SelectedBuilderCellLocationViewComponent selectedComponent, BuilderSelector selector)
        {
            if (selector.Type == StructureType.None && !builderController.HasDraft)
            {
                selectedComponent.SetEnabled(true);
            }
            else
            {
                selectedComponent.ClearSelected();
                selectedComponent.SetEnabled(false);
            }
        }
    }
}
