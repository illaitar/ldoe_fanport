namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class InitSaveValidatorStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "save_validator_init";
        public override string StepDescription => "Инициализируем валидатор сейвов";

        public InitSaveValidatorStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (_manager.SaveValidateController != null)
            {
                _manager.SaveValidateController.Dispose();
                _manager.SaveValidateController.Init();
            }

            CallCompleted();
        }
    }
}
