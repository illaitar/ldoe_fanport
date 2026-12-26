// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncStallSkinRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Sync;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncStallSkinRewardResultInfo : RewardResultInfo<SyncStallSkinRewardResult>
    {
        // PORTED_RVA: 0x48c31c8
        public SyncStallSkinRewardResultInfo(GameManager manager, SyncStallSkinRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c3228
        protected override void BuildRewardResultInfo()
        {
            SyncStallSkinsViewDescription view = _manager.References.SyncStallSkinsViewDescription[_rewardResult.StallSkin.Id];
            _rewardResultInfo.Add(new SingleRewardResultInfo(
                _rewardResult.StallSkin.Id,
                view.NotifySprite,
                1.0,
                view.Name,
                view.Description));
        }
    }
}
