namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class SetAnalyticsUserIdStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "set_analytics_user_id_step";
        public override string StepDescription => "Устанавливаем UserId в AdsManager";

        public SetAnalyticsUserIdStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.AdsManager.ChangeUserUid(_manager.Player.Uid);
            CallCompleted();
        }
    }
}
