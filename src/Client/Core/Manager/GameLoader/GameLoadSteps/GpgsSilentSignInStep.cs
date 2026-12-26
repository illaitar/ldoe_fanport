namespace Core.Manager.GameLoader.GameLoadSteps
{
    public class GpgsSilentSignInStep : global::Core.Manager.GameLoader.GameLoadSteps.GameLoadStep
    {
        public override string StepId => "gpgs_silent_sign_in";
        public override string StepDescription => "Тихий вход в Google Play Games без UI; результат не ждём";

        public GpgsSilentSignInStep(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Manager.GameManagerContext context)
            : base(manager, context)
        {
        }

        protected override void OnLoad()
        {
            if (global::Assets.ThirdParty.NativeUtils.AndroidNativeUtils.IsGooglePlayServicesAvailable)
            {
                SignIn();
            }

            CallCompleted();
        }

        private static void SignIn()
        {
            global::Assets.Core.Manager.Gpgs.PlayGamesSignIn.Authenticate(status => { });
        }
    }
}
