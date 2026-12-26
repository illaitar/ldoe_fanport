// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorRewardCell
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Shop.RewardInfo;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public sealed class ExtractorRewardCell : RewardCell
    {
        private DragBoxRewardViewSettings _rewardViewSettings;
        private DragBoxRewardViewResolver _dragBoxRewardViewResolver;
        private DragBoxRewardViewBinder _dragBoxRewardViewBinder;

        // PORTED_RVA: 0x51820a4
        protected override void OnInit()
        {
            _dragBoxRewardViewResolver = new DragBoxRewardViewResolver(_manager, _rewardViewSettings);
            _dragBoxRewardViewBinder = new DragBoxRewardViewBinder(_manager, _container.transform);
        }

        // PORTED_RVA: 0x517f21c
        public void SetupRewardViewSettings(DragBoxRewardViewSettings settings)
        {
            _rewardViewSettings = settings ?? DragBoxRewardViewSettings.Empty;
            if (InitedController)
            {
                _dragBoxRewardViewResolver = new DragBoxRewardViewResolver(_manager, _rewardViewSettings);
            }
        }

        // PORTED_RVA: 0x5182180
        public void SetupReputationConverterId(string converterId)
        {
            SetupRewardViewSettings(new DragBoxRewardViewSettings(
                converterId,
                _rewardViewSettings.ReputationIconId,
                _rewardViewSettings.ReputationState,
                _rewardViewSettings.StarState));
        }

        // PORTED_RVA: 0x5182214
        protected override void OnDraw()
        {
            base.OnDraw();
            _dragBoxRewardViewBinder.Apply(_dragBoxRewardViewResolver.Resolve(_info.Id));
        }

        // PORTED_RVA: 0x5182284
        public void SetReputationState(int reputationState)
        {
            SetupRewardViewSettings(new DragBoxRewardViewSettings(
                _rewardViewSettings.ConverterId,
                _rewardViewSettings.ReputationIconId,
                reputationState,
                _rewardViewSettings.StarState));
        }

        // PORTED_RVA: 0x5182318
        public ExtractorRewardCell()
        {
            _rewardViewSettings = DragBoxRewardViewSettings.Empty;
            SetTooltipEnableState(true);
        }
    }
}
