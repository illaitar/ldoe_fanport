namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class CryptoInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "crypto_init";
        public override string StepDescription => "Инициализируем CryptoManager: сейв и хранилище auth-пары. Должен идти до auth_init и load_player";

        public CryptoInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.CryptoManager.Init(_manager);
            CallCompleted();
        }
    }
}
