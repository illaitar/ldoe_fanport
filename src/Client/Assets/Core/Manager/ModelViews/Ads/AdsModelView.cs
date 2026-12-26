// PORTED_CLASS: Assets.Core.Manager.ModelViews.Ads.AdsModelView
using System;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager.ModelViews.Ads
{
    public class AdsModelView
    {
        // PORTED_RVA: 0x5858300
        public event Action<IAdsContext, Action<bool>> ShowAdsStarted;

        // PORTED_RVA: 0x5858460
        public event CheckAdsAvailableHandler CheckAdsAvailable;

        // PORTED_RVA: 0x5858598
        public IAwaiter<bool> ShowAds(IAdsContext context)
        {
            if (ShowAdsStarted == null)
            {
                return CompletedAwaiter.Default<bool>();
            }

            var awaiter = new Awaiter<bool>();
            ShowAdsStarted(context, result => awaiter.Complete(result));
            return awaiter;
        }

        // PORTED_RVA: 0x585873c
        public bool CheckAvailable(EntityContext context, string adUnit)
        {
            if (CheckAdsAvailable == null)
            {
                return false;
            }

            if (!CheckAdsAvailable())
            {
                return false;
            }

            return GetRemainingImpressions(context, adUnit).Item1 > 0;
        }

        // PORTED_RVA: 0x5858798
        public bool CheckAdsReady()
        {
            return CheckAdsAvailable != null && CheckAdsAvailable();
        }

        // PORTED_RVA: 0x5858918
        public bool CheckSkipAdsAvailable(EntityContext context, string adUnit)
        {
            return AdsHelper.CheckSkipAdsAvailable(context, adUnit);
        }

        // PORTED_RVA: 0x58587b8
        public ValueTuple<int, int> GetRemainingImpressions(EntityContext context, string adUnit)
        {
            var resource = AdsHelper.GetImpressionsCountResource(context, adUnit);
            var maximum = (int)resource.Maximum;
            var amount = (int)resource.Amount;
            return new ValueTuple<int, int>(maximum - amount, maximum);
        }

        // PORTED_RVA: 0x5858924
        public AdsModelView()
        {
        }
    }
}
