namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class UnlockCryptoManagerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "unlock_crypto_manager";
        public override string StepDescription => "Активируем сохранение";

        public UnlockCryptoManagerStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Assets.Core.Manager.CryptoManager.Unlock();
            CallCompleted();
        }
    }
}
