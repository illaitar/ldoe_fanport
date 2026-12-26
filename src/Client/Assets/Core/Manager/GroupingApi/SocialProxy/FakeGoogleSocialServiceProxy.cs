// PORTED_CLASS: Assets.Core.Manager.GroupingApi.SocialProxy.FakeGoogleSocialServiceProxy
namespace Assets.Core.Manager.GroupingApi.SocialProxy
{
    public class FakeGoogleSocialServiceProxy : global::Assets.Core.Manager.GroupingApi.SocialProxy.IGoogleSocialServiceProxy
    {
        // PORTED_RVA: 0x5866a48
        // PORTED_RVA: 0x5866a4c
        public event global::System.Action SignedIntoGoogleSdk
        {
            add { }
            remove { }
        }

        // PORTED_RVA: 0x5866a40
        public bool IsLoggedIntoGoogleSdk()
        {
            return false;
        }

        // PORTED_RVA: 0x5866a50
        public void RequestAccessGrant(global::System.Action<string> callback)
        {
            callback?.Invoke("");
        }

        // PORTED_RVA: 0x5866ab0
        public FakeGoogleSocialServiceProxy()
        {
        }
    }
}
