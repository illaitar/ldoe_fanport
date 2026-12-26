// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.WeaponPerkController
namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class WeaponPerkController : UiSwithButtonController
    {
        // PORTED_RVA: 0x4d1076c
        public override string KeyId => "weapon_perk_button";

        // PORTED_RVA: 0x4d107ac
        public override string InputActionId => "Battle/WeaponPerk";

        // PORTED_RVA: 0x4d107ec
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4d107f0
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d107f4
        protected override void OnSetButtonEnable(bool state)
        {
            if (!state)
            {
                _buttonViewModel.CallUp();
            }
        }

        // PORTED_RVA: 0x4d108ac
        public WeaponPerkController()
        {
        }
    }
}
