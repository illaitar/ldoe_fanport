// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.BuildButtonsController
using Assets.Core.Any;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons.ButtonsBehaviors;
using Assets.Core.Manager;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuildButtons
{
    public class BuildButtonsController : ControllerBase
    {
        public BuildButtonsContainer Container;
        private GameManager _manager;
        private BattleController _battleController;
        private BuilderController _builderController;
        private readonly BuildButtonsViewModel _viewModel;
        private BuilderNotifyController _builderNotifyController;

        // PORTED_RVA: 0x4cbec44
        public void Init(GameManager manager, BattleController battleController)
        {
            if (InitedController)
            {
                return;
            }

            _battleController = battleController;
            _manager = manager;
            _builderController = battleController.BuilderController;
            foreach (BaseBuildButtonController button in Container.Buttons)
            {
                button.Init(_manager, _builderController, _viewModel);
            }

            Container.FollowUi.Init(_battleController.BattleUiController.MainCanvas, _battleController.BattleUiController.MainCamera);
            _builderNotifyController = new BuilderNotifyController(_manager, Container.Tooltip, _battleController, _viewModel);
            _builderNotifyController.Activate();
            CallInited();
        }

        // PORTED_RVA: 0x4cbefe8
        public void Show(BuilderStructureControllerBase item, BuildButtons type)
        {
            Container.RootGo.SetActive(true);
            Container.Background.SetActive(true);
            Container.FollowUi.Follow(new FollowTransformTarget(item.Container.Transform, true));
            if (type == BuildButtons.BuildingEdit)
            {
                _viewModel.UpgradableStructureEditStarted?.Invoke(item.GetNextStructureView());
            }

            _viewModel.ButtonsState.Item = new BuildButtonsType
            {
                StructureController = item,
                Type = type,
            };
        }

        // PORTED_RVA: 0x4cbf188
        public void Hide()
        {
            if (!InitedController)
            {
                return;
            }

            Container.RootGo.SetActive(false);
            Container.Background.SetActive(false);
            Container.FollowUi.StopFollow();
            _builderNotifyController.Hide();
        }

        // PORTED_RVA: 0x4cbf220
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            foreach (BaseBuildButtonController button in Container.Buttons)
            {
                button.Dispose();
            }

            Container.Tooltip.Dispose();
            _builderNotifyController.Deactivate();
            CallDisposed();
        }

        // PORTED_RVA: 0x4cbf3a4
        public BuildButtonsController()
        {
            _viewModel = new BuildButtonsViewModel();
        }
    }
}
