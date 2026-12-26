// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.BlockUiEnableStatusChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class BlockUiEnableStatusChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.BlockUiEnableStatusDescription>
    {
        private global::Assets.Core.Models.Characters.CharacterModel _character;

        // PORTED_RVA: 0x4d17e30
        protected override void OnInit()
        {
            _character = Manager.Player.Character;
        }

        // PORTED_RVA: 0x4d17e64
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4d17e68
        public override void CheckStatus()
        {
            Enabled = !Description.RequirementState;
        }

        // PORTED_RVA: 0x4d17f08
        public BlockUiEnableStatusChecker()
        {
        }
    }
}
