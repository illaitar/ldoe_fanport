// PORTED_CLASS: Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsFinishEventArgs
namespace Assets.Core.Manager.Ads.AdsUnityEditor.Core
{
    public class AdsFinishEventArgs : global::System.EventArgs
    {
        // PORTED_RVA: 0x5b4bcac
        public global::Assets.Core.Manager.Ads.AdsShowResult ShowResult { get; }

        // PORTED_RVA: 0x5b4bcb4
        public AdsFinishEventArgs(global::Assets.Core.Manager.Ads.AdsShowResult showResult)
        {
            ShowResult = showResult;
        }
    }
}
