// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.SkinSyncRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Sync.Skins;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public class SkinSyncRewardInfo : SyncRewardInfo<SkinReward>
    {
        // PORTED_RVA: 0x480e8ac
        public SkinSyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, SkinReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480e91c
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            yield return new SyncSkinRewardResult(_reward.RewardDescription);
        }

        // PORTED_RVA: 0x480e9d0
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            SyncCharacterSkinGroupViewDescription groupView = _context.References.SyncCharacterSkinGroupViewDescriptions[_reward.RewardDescription.SkinGroup.Id];
            SyncCharacterSkinViewDescription skinView = groupView.GetSkin(_reward.RewardDescription.Skin.Id);
            SingleRewardInfo info = new SingleRewardInfo(
                skinView.Id,
                skinView.NotifySprite,
                1.0,
                skinView.Name,
                skinView.Description);
            info.SetSyncSkin(_reward.RewardDescription.SkinGroup.Id);
            info.SetSync(true);
            yield return info;
        }
    }
}
