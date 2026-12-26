namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class KefirIdSignInRewardStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "kefir_id_sign_in_reward";
        public override string StepDescription => "Выдаём награду за вход новым аккаунтом Kefir ID";

        public KefirIdSignInRewardStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            _manager.KefirIdSignInRewardProvider.AwardPendingSignInReward();
            CallCompleted();
        }
    }
}
