// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyCategorySubsection
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public sealed class SupplyCategorySubsection : TagsCategorySubsection
    {
        private readonly string _supplyViewStateId;

        // PORTED_RVA: 0x5f37d68
        public string SupplyLocationComponentId { get; }
        // PORTED_RVA: 0x5f37d70
        public string SupplySelectLocationComponentId { get; }
        // PORTED_RVA: 0x5f37d78
        public string PipeDraftLocationViewComponentId { get; }
        // PORTED_RVA: 0x5f37d80
        public IReadOnlyList<int> PreferredDraftCells { get; }

        // PORTED_RVA: 0x5f37d88
        public SupplyCategorySubsection(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _supplyViewStateId = descrNode.GetString("supply_view_state_id", string.Empty);
            SupplyLocationComponentId = descrNode.GetString("supply_location_component_id", string.Empty);
            SupplySelectLocationComponentId = descrNode.GetString("supply_select_location_component_id", string.Empty);
            PipeDraftLocationViewComponentId = descrNode.GetString("pipe_draft_location_view_component_id", string.Empty);
            PreferredDraftCells = descrNode.GetIntList("preferred_draft_cells");
        }

        // PORTED_RVA: 0x5f37fc4
        public SupplyViewState GetViewState()
        {
            if (_supplyViewStateId == "food")
            {
                return SupplyViewState.Food;
            }
            if (_supplyViewStateId == "sewerage")
            {
                return SupplyViewState.Sewerage;
            }
            if (_supplyViewStateId == "electricity")
            {
                return SupplyViewState.Electricity;
            }
            return SupplyViewState.None;
        }
    }
}
