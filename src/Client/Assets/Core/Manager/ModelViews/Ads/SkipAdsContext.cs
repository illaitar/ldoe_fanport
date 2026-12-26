// PORTED_CLASS: Assets.Core.Manager.ModelViews.Ads.SkipAdsContext
using Assets.Core.Manager.Ads;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager.ModelViews.Ads
{
    public readonly struct SkipAdsContext : IAdsContext
    {
        private readonly EntityContext _context;
        private readonly IAdsContext _wrappedAdsContext;
        private readonly string _analyticsLabel;
        private readonly string _analyticsSublabel;
        private readonly int _analyticsValue;

        // PORTED_RVA: 0x58599f4
        public string ActionId => _wrappedAdsContext.ActionId;

        // PORTED_RVA: 0x5859a94
        public string AdUnit => _wrappedAdsContext.AdUnit;

        // PORTED_RVA: 0x5859b38
        public string Placement => _wrappedAdsContext.Placement;

        // PORTED_RVA: 0x5859bdc
        public IArguments Arguments => _wrappedAdsContext.Arguments;

        // PORTED_RVA: 0x5859c80
        public SkipAdsContext(EntityContext context, IAdsContext wrappedAdsContext)
        {
            _context = context;
            _wrappedAdsContext = wrappedAdsContext;
            _analyticsLabel = wrappedAdsContext.Arguments?.GetString("analytics_label", "") ?? string.Empty;
            _analyticsSublabel = wrappedAdsContext.Arguments?.GetString("sublabel", "") ?? string.Empty;
            _analyticsValue = (int)(wrappedAdsContext.Arguments?.GetLong("analytics_value", 1L) ?? 1L);
        }

        // PORTED_RVA: 0x585a068
        public bool Check()
        {
            return true;
        }

        // PORTED_RVA: 0x585a070
        public async IAwaiter<bool> ResolveWatchedAds(AdsShowResult adRewardState, bool sendAnalytics = true)
        {
            var result = await _wrappedAdsContext.ResolveWatchedAds(adRewardState, false);
            var status = result ? "subscription" : "drop";
            if (sendAnalytics)
            {
                _context.AnalyticsManager.SendActionAds(Placement, status, _analyticsSublabel, _analyticsValue, _analyticsLabel);
            }

            return result;
        }
    }
}
