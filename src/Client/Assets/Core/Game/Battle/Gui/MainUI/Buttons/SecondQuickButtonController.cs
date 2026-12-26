// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.SecondQuickButtonController
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class SecondQuickButtonController : QuickButtonController
    {
        private QuickButtonContainer _container;

        // PORTED_RVA: 0x4d0a30c
        public override string InputActionId => "Battle/QuickSlot2";

        // PORTED_RVA: 0x4d0a34c
        protected override void OnInit()
        {
            AttachToCharacterMove();
            _container = (QuickButtonContainer)Container;
            _container.Init(Manager.EntityContext);
            _dpadController = _container.DpadController;
            _dpadController.Init(Manager, new QuickButtonDpadProducer(Manager, "second_quick"));
        }

        // PORTED_RVA: 0x4d0a4bc
        public SecondQuickButtonController()
        {
        }
    }
}
