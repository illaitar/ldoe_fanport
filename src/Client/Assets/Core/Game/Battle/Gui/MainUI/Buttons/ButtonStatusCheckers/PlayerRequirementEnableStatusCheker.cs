// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.PlayerRequirementEnableStatusCheker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class PlayerRequirementEnableStatusCheker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.PlayerRequirementEnableStatusDescription>
    {
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement;

        // PORTED_RVA: 0x4d1aec4
        protected override void OnInit()
        {
            _requirement = Manager.References.Requirements[Description.RequirementId].Requirement;
        }

        // PORTED_RVA: 0x4d1afc4
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4d1afc8
        public override void CheckStatus()
        {
            Enabled = _requirement.Check(Manager.Player) == Description.RequirementState;
        }

        // PORTED_RVA: 0x4d1b0cc
        public PlayerRequirementEnableStatusCheker()
        {
        }
    }
}
