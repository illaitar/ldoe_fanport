using global::Assets.Core.Extensions;

namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class DisposeBattleStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "dispose_battle";
        public override string StepDescription => "Выгружаем игровую сцену (BattleController)";

        public DisposeBattleStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            if (_manager.GameSceneManager != null)
            {
                await global::Assets.Core.Extensions.AsyncExtensions.WaitForConditionAsync(() => !_manager.GameSceneManager.IsLoading).ContinueInMainThread();
                _manager.ModelView.DialogsModel.HideAllOverlayDialogs(false);
                _manager.ModelView.DialogsModel.HideDialogsClosedOnSceneRestart();
                if (_manager.GameSceneManager.CurrentScene != null
                    && _manager.GameSceneManager.CurrentScene.SceneController is global::Assets.Core.Game.Battle.BattleController battleController)
                {
                    battleController.Stop();
                    battleController.Dispose();
                }
            }

            CallCompleted();
        }
    }
}
