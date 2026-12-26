// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CharacterStateEnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class CharacterStateEnableStatusDescription : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusDescription
    {
        public string State
        {
            // PORTED_RVA: 0x4d190bc
            get;
            // PORTED_RVA: 0x4d190c4
            private set;
        }

        public global::System.Collections.Generic.List<string> ExceptStates
        {
            // PORTED_RVA: 0x4d190cc
            get;
            // PORTED_RVA: 0x4d190d4
            private set;
        }

        // PORTED_RVA: 0x4d190dc
        public CharacterStateEnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            State = descrNode.GetString("state", "");
            ExceptStates = descrNode.GetStringList("except");
        }
    }
}
