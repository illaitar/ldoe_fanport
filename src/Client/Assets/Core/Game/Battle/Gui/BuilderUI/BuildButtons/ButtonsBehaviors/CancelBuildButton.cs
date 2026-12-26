// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors.CancelBuildButton
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors
{
    public class CancelBuildButton : BaseBuildButtonController
    {
        // PORTED_RVA: 0x4cc0ab4
        public override void Init(GameManager manager, BuilderController builderController, BuildButtonsViewModel viewModel)
        {
            base.Init(manager, builderController, viewModel);
            CompareStates.Add(BuildButtons.Build);
            CompareStates.Add(BuildButtons.ItemPlace);
            CompareStates.Add(BuildButtons.ItemMove);
            CompareStates.Add(BuildButtons.WallDecorMove);
        }

        // PORTED_RVA: 0x4cc0c94
        // PORTED_RVA: 0x4cc0d60
        protected override async IAwaiter<bool> OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            BuildButtons type = ViewModel.ButtonsState.Item.Type;
            if (type == BuildButtons.Build || type == BuildButtons.ItemPlace)
            {
                CrashlyticsManager.CancelBuilding();
                BuilderController.CancelBuilding();
                BuilderController.BattleController.BattleUiController.Container.BuilderUiController.Reset();
            }
            else if (type == BuildButtons.ItemMove || type == BuildButtons.WallDecorMove)
            {
                CrashlyticsManager.CancelMoving();
                BuilderController.CancelMoving();
            }

            return true;
        }

        // PORTED_RVA: 0x4cc0d5c
        public CancelBuildButton()
        {
        }
    }
}
