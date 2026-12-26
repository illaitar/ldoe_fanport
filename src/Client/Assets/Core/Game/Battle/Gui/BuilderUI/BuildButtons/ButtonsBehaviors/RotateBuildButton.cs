// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.RotateBuildButton
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class RotateBuildButton : BaseBuildButtonController
    {
        // PORTED_RVA: 0x4cc5dc4
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.ItemPlace);
            CompareStates.Add(BuildButtons.ItemEdit);
            CompareStates.Add(BuildButtons.ItemMove);
            CompareStates.Add(BuildButtons.ItemEditWithDestroy);
        }

        // PORTED_RVA: 0x4cc5fa8
        // PORTED_RVA: 0x4cc6188
        protected override async IAwaiter<bool> OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            BuilderController.PrepareMoving();
            BuilderController.RotateBuilding();
            return true;
        }

        // PORTED_RVA: 0x4cc6070
        protected override bool Check()
        {
            return ViewModel.ButtonsState.Item.StructureController.StructureView.ShowRotateButtonRequirement
                .Check(Manager.Player, Manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4cc6184
        public RotateBuildButton()
        {
        }
    }
}
