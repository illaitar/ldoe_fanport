namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class PaymentsInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "PaymentsInitializationStep";
        public override string StepDescription => "Инициализация покупок";

        public PaymentsInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.PaymentsManagerSupervisor.Initialize(_manager.OpsTokenProvider);
            CallCompleted();
        }
    }
}
