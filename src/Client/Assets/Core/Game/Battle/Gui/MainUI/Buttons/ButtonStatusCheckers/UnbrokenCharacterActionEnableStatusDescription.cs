// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.UnbrokenCharacterActionEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class UnbrokenCharacterActionEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public global::System.Collections.Generic.List<string> ExceptStates
        {
            // PORTED_RVA: 0x4d1b1b8
            get;
            // PORTED_RVA: 0x4d1b1c0
            private set;
        }

        // PORTED_RVA: 0x4d1b1c8
        public UnbrokenCharacterActionEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            ExceptStates = descrNode.GetStringList("except");
        }
    }
}
