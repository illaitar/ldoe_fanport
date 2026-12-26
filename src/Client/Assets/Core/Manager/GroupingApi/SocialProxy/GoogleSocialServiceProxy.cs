// PORTED_CLASS: Assets.Core.Manager.GroupingApi.SocialProxy.GoogleSocialServiceProxy
namespace Assets.Core.Manager.GroupingApi.SocialProxy
{
    public class GoogleSocialServiceProxy : global::Assets.Core.Manager.GroupingApi.SocialProxy.IGoogleSocialServiceProxy
    {
        // PORTED_RVA: 0x5866ca4
        private static readonly global::System.Collections.Generic.List<global::GooglePlayGames.BasicApi.AuthScope> Scopes =
            new global::System.Collections.Generic.List<global::GooglePlayGames.BasicApi.AuthScope>
            {
                global::GooglePlayGames.BasicApi.AuthScope.PROFILE,
                global::GooglePlayGames.BasicApi.AuthScope.OPEN_ID
            };

        // PORTED_RVA: 0x5866b74
        // PORTED_RVA: 0x5866b80
        public event global::System.Action SignedIntoGoogleSdk
        {
            add => global::Assets.Core.Manager.Gpgs.PlayGamesSignIn.SignedIn += value;
            remove => global::Assets.Core.Manager.Gpgs.PlayGamesSignIn.SignedIn -= value;
        }

        // PORTED_RVA: 0x5866ab8
        public bool IsLoggedIntoGoogleSdk()
        {
            global::GooglePlayGames.PlayGamesPlatform instance = global::GooglePlayGames.PlayGamesPlatform.Instance;
            return instance.IsAuthenticated() && instance.localUser.authenticated;
        }

        // PORTED_RVA: 0x5866b8c
        public void RequestAccessGrant(global::System.Action<string> callback)
        {
            global::GooglePlayGames.PlayGamesPlatform.Instance.RequestServerSideAccess(false, Scopes, response => callback?.Invoke(response.GetAuthCode()));
        }

        // PORTED_RVA: 0x5865050
        public GoogleSocialServiceProxy()
        {
        }
    }
}
