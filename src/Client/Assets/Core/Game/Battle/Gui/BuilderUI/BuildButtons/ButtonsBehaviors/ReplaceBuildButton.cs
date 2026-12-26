// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.ReplaceBuildButton
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class ReplaceBuildButton : BaseBuildButtonController
    {
        // PORTED_RVA: 0x4cc59b0
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.ItemEdit);
            CompareStates.Add(BuildButtons.ItemEditWithDestroy);
            CompareStates.Add(BuildButtons.WallDecorEdit);
        }

        // PORTED_RVA: 0x4cc5b38
        // PORTED_RVA: 0x4cc5c04
        protected override async IAwaiter<bool> OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            BuilderController.PrepareMoving();
            return true;
        }

        // PORTED_RVA: 0x4cc5c00
        public ReplaceBuildButton()
        {
        }
    }
}
