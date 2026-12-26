// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.BlockUiEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class BlockUiEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public global::System.Collections.Generic.List<string> ExceptActions
        {
            // PORTED_RVA: 0x4d17f50
            get;
            // PORTED_RVA: 0x4d17f58
            private set;
        }

        // PORTED_RVA: 0x4d17f60
        public BlockUiEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            ExceptActions = descrNode.GetStringList("except");
        }
    }
}
