// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncSkinRewardResultInfo
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Sync.Skins;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncSkinRewardResultInfo : RewardResultInfo<SyncSkinRewardResult>
    {
        // PORTED_RVA: 0x48c2e48
        public SyncSkinRewardResultInfo(GameManager manager, SyncSkinRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c2ea8
        protected override void BuildRewardResultInfo()
        {
            SyncCharacterSkinGroupViewDescription groupView = _manager.References.SyncCharacterSkinGroupViewDescriptions[_rewardResult.RewardDescription.SkinGroup.Id];
            SyncCharacterSkinViewDescription skinView = groupView.GetSkin(_rewardResult.RewardDescription.Skin.Id);
            _rewardResultInfo.Add(new SingleRewardResultInfo(
                skinView.Id,
                skinView.NotifySprite,
                1.0,
                skinView.Name,
                skinView.Description));
        }
    }
}
