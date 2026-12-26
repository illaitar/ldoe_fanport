namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class IDFAStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        private readonly global::Assets.Core.Game.PlatformDependencySystems.Gallery.IosNativeCallbacks _callbacks;

        public override string StepId => "IDFA";
        public override string StepDescription => "Инициализируем рекламу. Инициализируем номер IDFA для айфонов. Вычисляем A/B версию.";

        public IDFAStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
            _callbacks = _manager.IosNativeCallbacks;
        }

        protected override void OnLoad()
        {
            _manager.AdsManager.Activate();
            if (!CheckToShow())
            {
                CallCompleted();
                return;
            }

            _manager.AdsManager.InitIdfaController();
            if (GetABVersion() == 0)
            {
                ShowSystemDialog();
            }
            else
            {
                ShowCustomDialog();
            }
        }

        private void ShowCustomDialog()
        {
            _manager.ModalDialogsManager.IdfaDialog.DialogHidden += OnCloseDialog;
            _manager.ModalDialogsManager.IdfaDialog.Show();
        }

        private void ShowSystemDialog()
        {
            _callbacks.OnAuthorizedIdfa += OnNativeCallback;
            _callbacks.OnErrorIdfa += OnNativeCallback;
            _manager.EntityContext.Player.Context.ModelView.IdfaModel.Show();
        }

        private void OnNativeCallback()
        {
            _callbacks.OnAuthorizedIdfa -= OnNativeCallback;
            _callbacks.OnErrorIdfa -= OnNativeCallback;
            CallCompleted();
        }

        private int GetABVersion()
        {
            return (int)_manager.References.Amounts["idfa_version"].Amount.Generate(_manager.Player);
        }

        private bool CheckToShow()
        {
            return _manager.References.Requirements["idfa_requirement"].Requirement.Check(_manager.Player);
        }

        private void OnCloseDialog()
        {
            _manager.ModalDialogsManager.IdfaDialog.DialogHidden -= OnCloseDialog;
            CallCompleted();
        }
    }
}
