// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.BuilderButtonContoller
using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class BuilderButtonContoller : UiSwithButtonController
    {
        private bool _isActive;

        // PORTED_RVA: 0x4d05460
        // PORTED_RVA: 0x4d05468
        public BuilderButtonContainer UseContainer { get; private set; }

        // PORTED_RVA: 0x4d05470
        public override string KeyId => "builder_button";

        // PORTED_RVA: 0x4d054b0
        public override string InputActionId => "Battle/Building";

        // PORTED_RVA: 0x4d054f0
        protected override void OnInit()
        {
            UseContainer = (BuilderButtonContainer)Container;
            if (global::Assets.Core.Game.OpenWorld.OpenWorldRuntime.IsEnabled
                && SceneController is global::Assets.Core.Game.Battle.BattleController bc
                && bc.CanBuild())
            {
                _isActive = true;
            }
            SetActive(_isActive);
        }

        // PORTED_RVA: 0x4d05584
        public void SetActive(bool active)
        {
            _isActive = active;
            Container.Root.SetSafeActive(active);
            if (active && !gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }

        // PORTED_RVA: 0x4d055a8
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d055ac
        public BuilderButtonContoller()
        {
        }
    }
}
