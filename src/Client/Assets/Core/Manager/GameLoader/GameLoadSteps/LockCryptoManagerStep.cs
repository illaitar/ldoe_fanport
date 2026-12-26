namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class LockCryptoManagerStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "lock_crypto_manager";
        public override string StepDescription => "Блокируем сохранение на время загрузки";

        public LockCryptoManagerStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            global::Assets.Core.Manager.CryptoManager.Lock();
            CallCompleted();
        }
    }
}
