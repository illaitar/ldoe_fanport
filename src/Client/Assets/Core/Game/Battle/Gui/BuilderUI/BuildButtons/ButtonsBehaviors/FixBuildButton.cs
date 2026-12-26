// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.FixBuildButton
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class FixBuildButton : BaseBuildButtonController
    {
        // PORTED_RVA: 0x4cc1f98
        protected override bool Check() => false;

        // PORTED_RVA: 0x4cc1fa0
        // PORTED_RVA: 0x4cc206c
        protected override async IAwaiter<bool> OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            return true;
        }

        // PORTED_RVA: 0x4cc2068
        public FixBuildButton()
        {
        }
    }
}
