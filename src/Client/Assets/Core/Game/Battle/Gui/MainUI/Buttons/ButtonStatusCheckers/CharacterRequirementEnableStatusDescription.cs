// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CharacterRequirementEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class CharacterRequirementEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public string RequirementId
        {
            // PORTED_RVA: 0x4d182c0
            get;
            // PORTED_RVA: 0x4d182c8
            private set;
        }

        // PORTED_RVA: 0x4d182d0
        public CharacterRequirementEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            RequirementId = descrNode.GetString("requirement_id", "");
        }
    }
}
