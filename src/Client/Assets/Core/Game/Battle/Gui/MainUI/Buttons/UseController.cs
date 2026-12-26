// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.UseController
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class UseController : UiSwithButtonController
    {
        private enum Context
        {
            Battle = 0,
            Transport = 1,
        }

        [SerializeField]
        private Context _context;

        // PORTED_RVA: 0x4d105e8
        public override string KeyId => "use_button";

        // PORTED_RVA: 0x4d10628
        public override string InputActionId => _context == Context.Battle ? "Battle/Interact" : "Transport/Leave";

        // PORTED_RVA: 0x4d10694
        protected override void OnSetButtonEnable(bool state)
        {
            if (!state)
            {
                _buttonViewModel.CallUp();
            }
        }

        // PORTED_RVA: 0x4d1074c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4d10750
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d10754
        public UseController()
        {
        }
    }
}
