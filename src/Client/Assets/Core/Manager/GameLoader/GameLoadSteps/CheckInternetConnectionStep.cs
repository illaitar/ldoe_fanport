namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class CheckInternetConnectionStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "check_internet_connection";
        public override string StepDescription => "Проверяем подключение к интернету";

        public CheckInternetConnectionStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override async void OnLoad()
        {
            if (global::Utils.Options.IsOfflineServer || global::Utils.Options.IsExternalOfflineServer)
            {
                CallCompleted();
                return;
            }

            global::System.ValueTuple<bool, string> result = await global::Assets.Core.Net.ConnectionHelper.IsInternetAvailableForLoading();
            if (result.Item1)
            {
                CallCompleted();
            }
            else
            {
                _manager.ModalDialogsManager.ConnectionLostDialog.ShowConnectionLost(global::Assets.Core.Net.ConnectionStatus.NoInternetConnection);
            }
        }
    }
}
