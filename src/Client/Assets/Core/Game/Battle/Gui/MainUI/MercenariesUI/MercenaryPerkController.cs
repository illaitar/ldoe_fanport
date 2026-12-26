// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenaryPerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle.Gui.MainUI.Buttons;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenaryPerkController : UiSwithButtonController
    {
        private string _keyId;

        // PORTED_RVA: 0x4cf9a7c
        public override string KeyId => _keyId;

        // PORTED_RVA: 0x4cf9a84
        public override string InputActionId => "Battle/Mercenary_Perk";

        // PORTED_RVA: 0x4cf9ac4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4cf9ac8
        public void SetKey(string key)
        {
            _keyId = key;
        }

        // PORTED_RVA: 0x4cf9ad0
        protected override void OnSetButtonEnable(bool state)
        {
            base.OnSetButtonEnable(state);
            if (!state)
            {
                _buttonViewModel.CallUp();
            }
        }

        // PORTED_RVA: 0x4cf9b98
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4cf9b9c
        public MercenaryPerkController()
        {
        }
    }
}
