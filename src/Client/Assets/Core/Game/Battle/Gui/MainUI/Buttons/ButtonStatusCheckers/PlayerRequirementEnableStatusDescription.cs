// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.PlayerRequirementEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class PlayerRequirementEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public string RequirementId
        {
            // PORTED_RVA: 0x4d1b114
            get;
        }

        // PORTED_RVA: 0x4d1b11c
        public PlayerRequirementEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            RequirementId = descrNode.GetString("requirement_id", "");
        }
    }
}
