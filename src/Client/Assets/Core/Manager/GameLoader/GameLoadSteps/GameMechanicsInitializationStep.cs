namespace Assets.Core.Manager.GameLoader.GameLoadSteps
{
    public class GameMechanicsInitializationStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "game_mechanics_init";
        public override string StepDescription => "Запускаем телеметрию. Выдаем load_game_reward ревард";

        public GameMechanicsInitializationStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (_manager.Player != null && _manager.SyncGameManager?.Models != null)
            {
                _manager.ServerCommandModelController.Init(_manager, _manager.Player, _manager.RequestManager.BtlConnection);
            }
            AwardLoadGameReward();
            CallCompleted();
        }

        private void AwardLoadGameReward()
        {
            _manager.References.Rewards["load_game_reward"].Reward.Award(_manager.Player);
        }
    }
}
