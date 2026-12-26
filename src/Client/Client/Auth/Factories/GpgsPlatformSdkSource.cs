// PORTED_CLASS: Client.Auth.Factories.GpgsPlatformSdkSource
using Client.Auth.KefirId.Apple;
using Client.Auth.KefirId.GameCenter;
using Client.Auth.KefirId.Gpgs;
using Client.Auth.KefirId.Huawei;

namespace Client.Auth.Factories
{
    public sealed class GpgsPlatformSdkSource : IPlatformSdkSource
    {
        // PORTED_RVA: 0x53c39ac
        public IGameCenterSdk CreateGameCenter() => null;

        // PORTED_RVA: 0x53c39b4
        public IAppleSignInSdk CreateAppleSignIn() => null;

        // PORTED_RVA: 0x53c39bc
        public IGpgsSignInSdk CreateGpgs() => new GpgsAuthSignInSdk();

        // PORTED_RVA: 0x53c3a10
        public IHuaweiSignInSdk CreateHuawei() => null;

        // PORTED_RVA: 0x53c3a18
        public GpgsPlatformSdkSource()
        {
        }
    }
}
