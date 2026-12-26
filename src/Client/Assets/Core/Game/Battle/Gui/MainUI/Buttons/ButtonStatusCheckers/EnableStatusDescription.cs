// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public abstract class EnableStatusDescription : global::Assets.Core.Models.Description.TypedDescription
    {
        public bool RequirementState
        {
            // PORTED_RVA: 0x4d19df8
            get;
        }

        public bool UiBlock
        {
            // PORTED_RVA: 0x4d19e00
            get;
            // PORTED_RVA: 0x4d19e08
            protected set;
        }

        // PORTED_RVA: 0x4d19774
        protected EnableStatusDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            RequirementState = descrNode.GetBool("require_state", true);
            UiBlock = false;
        }
    }
}
