// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CharacterRequirementEnableStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class CharacterRequirementEnableStatusChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CharacterRequirementEnableStatusDescription>
    {
        private global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _requirement;
        private global::Assets.Core.Models.Characters.CharacterModel _character;

        // PORTED_RVA: 0x4d18058
        protected override void OnInit()
        {
            _requirement = Manager.References.Requirements[Description.RequirementId].Requirement;
            _character = Manager.Player.Character;
        }

        // PORTED_RVA: 0x4d18180
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4d18184
        public override void CheckStatus()
        {
            Enabled = _requirement.Check(_character) == Description.RequirementState;
        }

        // PORTED_RVA: 0x4d18278
        public CharacterRequirementEnableStatusChecker()
        {
        }
    }
}
