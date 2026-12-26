// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.AutoUseController
namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class AutoUseController : UiSwithButtonController
    {
        // PORTED_RVA: 0x4d053cc
        public override string KeyId => "left_perk_button";

        // PORTED_RVA: 0x4d0540c
        public override string InputActionId => "Battle/Perk";

        // PORTED_RVA: 0x4d0544c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4d05450
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d05454
        public AutoUseController()
        {
        }
    }
}
