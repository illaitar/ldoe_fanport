// PORTED_CLASS: Assets.Core.Models.Builder.Building.SupplyGradableBuildingDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public sealed class SupplyGradableBuildingDescription : GradableBuildingDescription, ISupplyGradableBuildingDescription, IGradableBuildingDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5ef50e0
        public SupplyViewState SupplyViewState { get; }

        // PORTED_RVA: 0x5ef50e8
        public string SelectedCellId { get; }

        // PORTED_RVA: 0x5ef50f0
        public SupplyGradableBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SupplyViewState = descrNode.GetString("supply_view_state_id", string.Empty).GetSupplyViewState();
            SelectedCellId = descrNode.GetString("selected_cell_vcid", string.Empty);
        }
    }
}
