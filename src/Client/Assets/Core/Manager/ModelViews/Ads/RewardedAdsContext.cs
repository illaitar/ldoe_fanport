// PORTED_CLASS: Assets.Core.Manager.ModelViews.Ads.RewardedAdsContext
using Assets.Core.Manager.Ads;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager.ModelViews.Ads
{
    public readonly struct RewardedAdsContext : IAdsContext
    {
        private readonly EntityContext _context;
        private readonly IClientCommand _clientCommand;
        private readonly string _analyticsLabel;
        private readonly string _analyticsSublabel;
        private readonly int _analyticsValue;

        // PORTED_RVA: 0x5858ad4
        public string AdUnit { get; }

        // PORTED_RVA: 0x5858adc
        public string Placement { get; }

        // PORTED_RVA: 0x5858ae4
        public IArguments Arguments { get; }

        // PORTED_RVA: 0x5858aec
        public string ActionId { get; }

        // PORTED_RVA: 0x5858af4
        public string ActionFailId { get; }

        // PORTED_RVA: 0x5858afc
        public RewardedAdsContext(EntityContext context, string adUnit, IClientCommand clientCommand, string actionId = null, string actionFailId = null, IArguments arguments = null)
        {
            ActionId = actionId;
            AdUnit = adUnit;
            Placement = AdsHelper.GetPlacementFromAdUnit(context, adUnit);
            ActionFailId = actionFailId;
            Arguments = arguments;
            _context = context;
            _clientCommand = clientCommand;
            _analyticsLabel = arguments?.GetString("analytics_label", "") ?? string.Empty;
            _analyticsSublabel = arguments?.GetString("sublabel", "") ?? string.Empty;
            _analyticsValue = (int)(arguments?.GetLong("analytics_value", 1L) ?? 1L);
        }

        // PORTED_RVA: 0x5858df4
        public RewardedAdsContext(EntityContext context, string adUnit, string actionId = null, string actionFailId = null, IArguments arguments = null)
            : this(context, adUnit, new SpendAdImpressionCommand(context.Player), actionId, actionFailId, arguments)
        {
        }

        // PORTED_RVA: 0x5858eb0
        public bool Check()
        {
            if (string.IsNullOrEmpty(ActionId))
            {
                return true;
            }

            return _context.References.Actions[ActionId].Check(_context.Player);
        }

        // PORTED_RVA: 0x5858fcc
        public async IAwaiter<bool> ResolveWatchedAds(AdsShowResult adRewardState, bool sendAnalytics = true)
        {
            if (adRewardState == AdsShowResult.Completed)
            {
                var (result, _) = await _context.Player.ServerCommandModel.AddAction(_clientCommand);
                if (!result.IsLeft)
                {
                    Complete(sendAnalytics);
                    return true;
                }

                Fail(AdsShowResult.Failed, sendAnalytics);
            }
            else
            {
                Fail(adRewardState, sendAnalytics);
            }

            return false;
        }

        // PORTED_RVA: 0x58590cc
        private void Complete(bool sendAnalytics = true)
        {
            if (sendAnalytics)
            {
                _context.AnalyticsManager.SendActionAds(Placement, "full", _analyticsSublabel, _analyticsValue, _analyticsLabel);
            }

            if (string.IsNullOrEmpty(ActionId))
            {
                return;
            }

            if (!_context.References.Actions.TryGetValue(ActionId, out var action))
            {
                return;
            }

            if (action.Check(_context.Player))
            {
                action.Make(_context.Player);
            }
        }

        // PORTED_RVA: 0x58592b4
        private void Fail(AdsShowResult adRewardState, bool sendAnalytics = true)
        {
            if (sendAnalytics)
            {
                var status = adRewardState == AdsShowResult.Failed ? "drop" : "skip";
                _context.AnalyticsManager.SendActionAds(Placement, status, _analyticsSublabel, _analyticsValue, _analyticsLabel);
            }

            if (string.IsNullOrEmpty(ActionFailId))
            {
                return;
            }

            if (!_context.References.Actions.TryGetValue(ActionFailId, out var action))
            {
                return;
            }

            if (action.Check(_context.Player))
            {
                action.Make(_context.Player);
            }
        }
    }
}
