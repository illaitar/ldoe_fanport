using global::Assets.Core.Extensions;
using global::Extensions;

namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class StartSceneInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private static bool _fistLaunch = true;
        private string _nextLevelId;
        private static int _countLoad;
        private const string _defaultServer = "Server 1";

        public override string StepId => "start_scene_initialization";
        public override string StepDescription => "Грузим синхронные сцены, если находимся в синхроне";

        public StartSceneInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (_manager.IsSyncScene)
            {
                CallCompleted();
                return;
            }

            _manager.SyncGameManager.BattleSessionManager.Init();
            _manager.SoundManager.PlayMusic("music_startup", null, true, 2f);

            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SceneSelectors.SyncSceneSelector syncSceneSelector =
                new global::Assets.Core.Manager.GameLoader.GameLoadSteps.SceneSelectors.SyncSceneSelector(_manager);
            syncSceneSelector.Selected += OnSceneSelect;
            syncSceneSelector.Failed += OnSceneSelectFail;
            syncSceneSelector.Start();
        }

        private void OnSceneSelect(string sceneName)
        {
            _nextLevelId = sceneName;
            _manager.StartCoroutine(LoadScene());
        }

        private void OnSceneSelectFail()
        {
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SceneSelectors.SingleSceneSelector singleSceneSelector =
                new global::Assets.Core.Manager.GameLoader.GameLoadSteps.SceneSelectors.SingleSceneSelector(_manager);
            singleSceneSelector.Selected += OnSceneSelect;
            singleSceneSelector.Start();
        }

        private global::System.Collections.IEnumerator LoadScene()
        {
            if (_countLoad == 0)
            {
                _countLoad++;
            }

            if (string.IsNullOrEmpty(_manager.Player.ServerName))
            {
                SelectServer();
            }
            else
            {
                LoadStartLevel();
            }

            yield break;
        }

        private void SelectServer()
        {
            global::System.Collections.Generic.IDictionary<string, object> requirementNode =
                _manager.References.ContentViews["server_selection_dialog"].ParamsNode.TryGetNode("show_on_start_requirement");
            global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement requirement =
                global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(
                    requirementNode.GetString("type", "false"),
                    new object[] { requirementNode });

            if (!requirement.Check(_manager.Player))
            {
                OnServerSelected(_defaultServer);
                return;
            }

            _manager.ModalDialogsManager.ServerSelectionDialogController.AddOnClosed(OnServerSelected);
            _manager.ModalDialogsManager.ServerSelectionDialogController.Show();
        }

        private void OnServerSelected(string serverName)
        {
            _manager.Player.SetServerId(serverName);
            ShowCustomizationDialogOrStartGame();
        }

        private void ShowCustomizationDialogOrStartGame()
        {
            string requirementId = _manager.References.Dialogs["customization"].Params.GetString("show_on_start_requirement", string.Empty);
            if (!_manager.References.Requirements[requirementId].Requirement.Check(_manager.Player))
            {
                LoadStartLevel();
                return;
            }

            global::System.Collections.Generic.Dictionary<string, object> dialogArgs =
                new global::System.Collections.Generic.Dictionary<string, object>
                {
                    { "isFirstTime", true }
                };
            _manager.ModelView.ModalDialogModelView.ShowDialogAsync(
                new global::Assets.Core.Manager.ModelViews.DialogParams("customization", dialogArgs));
            _manager.ModelView.ModalDialogModelView.Dialogs.AddOnHiddenCurrent(OnCustomization);
            _manager.ModelView.ModalDialogModelView.Dialogs.OnHideDialogsImmediately += OnHideDialogsImmediately;
        }

        private void OnHideDialogsImmediately()
        {
            _manager.ModelView.ModalDialogModelView.Dialogs.OnHideDialogsImmediately -= OnHideDialogsImmediately;
            CallCompleted();
        }

        private void OnCustomization(string dialogId)
        {
            _manager.ModelView.ModalDialogModelView.Dialogs.RemoveOnHiddenCurrent(OnCustomization);
            _manager.ModelView.ModalDialogModelView.Dialogs.OnHideDialogsImmediately -= OnHideDialogsImmediately;
            string gender = _manager.Player.Character.Stats["gender"].GetAmount() != 0.0 ? "female" : "male";
            _manager.AnalyticsManager.CustomizationUse(gender);
            LoadStartLevel();
        }

        private async void LoadStartLevel()
        {
            if (_fistLaunch)
            {
                _fistLaunch = false;
                _manager.GameSceneManager.OnSceneLoaded += OnSceneLoaded;
            }

            _manager.GameSceneManager.SwitchLevel(_nextLevelId);
            await global::Assets.Core.Extensions.AsyncExtensions.WaitForFrames(2);
            CallCompleted();
        }

        private void OnSceneLoaded()
        {
            _manager.GameSceneManager.OnSceneLoaded -= OnSceneLoaded;
        }

        private static void ResetStatics()
        {
            _fistLaunch = true;
            _countLoad = 0;
        }
    }
}
