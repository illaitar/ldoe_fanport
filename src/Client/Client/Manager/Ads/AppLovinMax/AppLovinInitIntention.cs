// PORTED_CLASS: Client.Manager.Ads.AppLovinMax.AppLovinInitIntention
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Client.Manager.Ads.AppLovinMax
{
    public class AppLovinInitIntention
    {
        private readonly Awaiter<MaxSdkBase.SdkConfiguration> _initializationAwaiter = new Awaiter<MaxSdkBase.SdkConfiguration>();

        // PORTED_RVA: 0x4eac504
        public AppLovinInitIntention()
        {
        }

        // PORTED_RVA: 0x4eac3e4
        public async IAwaiter<MaxSdkBase.SdkConfiguration> Init()
        {
            MaxSdkCallbacks.OnSdkInitializedEvent += OnSdkInitialized;
            MaxSdk.InitializeSdk();
            MaxSdkBase.SdkConfiguration result = await _initializationAwaiter.ContinueInMainThread();
            MaxSdkCallbacks.OnSdkInitializedEvent -= OnSdkInitialized;
            return result;
        }

        // PORTED_RVA: 0x4eac4ac
        private void OnSdkInitialized(MaxSdkBase.SdkConfiguration configuration)
        {
            _initializationAwaiter.Complete(configuration);
        }
    }
}
