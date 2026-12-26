namespace Client.Manager.GameLoader.GameLoadSteps
{
    public class RequestTournamentRewardsStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "request_tournament_rewards";
        public override string StepDescription => "Запрашиваем награды кооп турниры";

        public RequestTournamentRewardsStep(global::Assets.Core.Manager.GameManager gameManager, global::Assets.Core.Manager.GameManagerContext context)
            : base(gameManager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.Player.CompletedClanTournamentsModel.RequestTournamentRewards();
            CallCompleted();
        }
    }
}
