// PORTED_CLASS: Client.Auth.Factories.EmptyPlatformSdkSource
using Client.Auth.KefirId.Apple;
using Client.Auth.KefirId.GameCenter;
using Client.Auth.KefirId.Gpgs;
using Client.Auth.KefirId.Huawei;

namespace Client.Auth.Factories
{
    public sealed class EmptyPlatformSdkSource : IPlatformSdkSource
    {
        // PORTED_RVA: 0x53c3984
        public IGameCenterSdk CreateGameCenter() => null;

        // PORTED_RVA: 0x53c398c
        public IAppleSignInSdk CreateAppleSignIn() => null;

        // PORTED_RVA: 0x53c3994
        public IGpgsSignInSdk CreateGpgs() => null;

        // PORTED_RVA: 0x53c399c
        public IHuaweiSignInSdk CreateHuawei() => null;

        // PORTED_RVA: 0x53c39a4
        public EmptyPlatformSdkSource()
        {
        }
    }
}
