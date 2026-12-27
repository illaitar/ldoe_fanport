// PORTED_CLASS: Assets.Core.Manager.Gpgs.PlayGamesSignIn
namespace Assets.Core.Manager.Gpgs
{
    public static class PlayGamesSignIn
    {
        // PORTED_RVA: 0x589812c
        // PORTED_RVA: 0x58981e4
        public static event global::System.Action SignedIn;

        // PORTED_RVA: 0x589829c
        public static bool IsSignedIn => global::GooglePlayGames.PlayGamesPlatform.Instance != null && global::GooglePlayGames.PlayGamesPlatform.Instance.IsAuthenticated();

        // PORTED_RVA: 0x588edd8
        public static void Authenticate(global::System.Action<global::GooglePlayGames.BasicApi.SignInStatus> callback)
        {
            if (global::GooglePlayGames.PlayGamesPlatform.Instance == null)
            {
                callback?.Invoke(global::GooglePlayGames.BasicApi.SignInStatus.Canceled);
                return;
            }
            global::GooglePlayGames.PlayGamesPlatform.Instance.Authenticate(WithSignedInEvent(callback));
        }

        // PORTED_RVA: 0x5898378
        public static void ManuallyAuthenticate(global::System.Action<global::GooglePlayGames.BasicApi.SignInStatus> callback)
        {
            if (global::GooglePlayGames.PlayGamesPlatform.Instance == null)
            {
                callback?.Invoke(global::GooglePlayGames.BasicApi.SignInStatus.Canceled);
                return;
            }
            global::GooglePlayGames.PlayGamesPlatform.Instance.ManuallyAuthenticate(WithSignedInEvent(callback));
        }

        // PORTED_RVA: 0x58982bc
        // PORTED_RVA: 0x58983c0
        private static global::System.Action<global::GooglePlayGames.BasicApi.SignInStatus> WithSignedInEvent(global::System.Action<global::GooglePlayGames.BasicApi.SignInStatus> callback)
        {
            return status =>
            {
                callback?.Invoke(status);
                if (status == global::GooglePlayGames.BasicApi.SignInStatus.Success)
                {
                    SignedIn?.Invoke();
                }
            };
        }
    }
}
