// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.AttackController
namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class AttackController : UiSwithButtonController
    {
        // PORTED_RVA: 0x4d05194
        public override string KeyId => "attack_button";

        // PORTED_RVA: 0x4d051d4
        public override string InputActionId => "Battle/Attack";

        // PORTED_RVA: 0x4d05214
        protected override void OnSetButtonEnable(bool state)
        {
            if (!state)
            {
                CancelPress();
            }
        }

        // PORTED_RVA: 0x4d05264
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4d05268
        protected override void OnCancel()
        {
            base.OnCancel();
            _buttonViewModel.CallUp();
        }

        // PORTED_RVA: 0x4d053b8
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d053bc
        public AttackController()
        {
        }
    }
}
