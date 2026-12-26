// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CurrentEntityActionTypeChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class CurrentEntityActionTypeChecker : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.CurrentEntityActionTypeEnableStatusDescription>
    {
        private global::Assets.Core.Models.Characters.CharacterModel _character;

        // PORTED_RVA: 0x4d191ac
        protected override void OnInit()
        {
            _character = Manager.Player.Character;
        }

        // PORTED_RVA: 0x4d191e0
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4d191e4
        public override void CheckStatus()
        {
            Enabled = string.Empty == Description.ActionType;
        }

        // PORTED_RVA: 0x4d19294
        public CurrentEntityActionTypeChecker()
        {
        }
    }
}
