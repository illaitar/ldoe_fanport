// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CurrentEntityActionTypeEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class CurrentEntityActionTypeEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public string ActionType
        {
            // PORTED_RVA: 0x4d192dc
            get;
            // PORTED_RVA: 0x4d192e4
            private set;
        }

        // PORTED_RVA: 0x4d192ec
        public CurrentEntityActionTypeEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            ActionType = descrNode.GetString("action_type", "");
        }
    }
}
