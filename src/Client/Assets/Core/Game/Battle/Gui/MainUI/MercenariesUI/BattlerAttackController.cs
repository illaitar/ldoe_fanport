// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.BattlerAttackController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Buttons;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class BattlerAttackController : UiSwithButtonController
    {
        // PORTED_RVA: 0x4cf6b00
        public override string KeyId => "battler_attack_button";

        // PORTED_RVA: 0x4cf6b40
        protected override void OnSetButtonEnable(bool state)
        {
            base.OnSetButtonEnable(state);
            if (!state)
            {
                _buttonViewModel.CallUp();
            }
        }

        // PORTED_RVA: 0x4cf6c08
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4cf6c0c
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4cf6c10
        protected override void SelfOnDisable()
        {
            base.SelfOnDisable();
            _buttonViewModel.CallUp();
        }

        // PORTED_RVA: 0x4cf6cc0
        public BattlerAttackController()
        {
        }
    }
}
