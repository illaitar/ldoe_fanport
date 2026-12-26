// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SneakController
namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SneakController : UiSwithButtonController
    {
        // PORTED_RVA: 0x4d0adb8
        public override string KeyId => "right_perk_button";

        // PORTED_RVA: 0x4d0adf8
        public override string InputActionId => "Battle/MovementPerk";

        // PORTED_RVA: 0x4d0ae38
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4d0ae3c
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d0ae40
        public SneakController()
        {
        }
    }
}
