// PORTED_CLASS: Client.Auth.Factories.IPlatformSdkSource
namespace Client.Auth.Factories
{
    public interface IPlatformSdkSource
    {
        global::Client.Auth.KefirId.GameCenter.IGameCenterSdk CreateGameCenter();
        global::Client.Auth.KefirId.Apple.IAppleSignInSdk CreateAppleSignIn();
        global::Client.Auth.KefirId.Gpgs.IGpgsSignInSdk CreateGpgs();
        global::Client.Auth.KefirId.Huawei.IHuaweiSignInSdk CreateHuawei();
    }
}
