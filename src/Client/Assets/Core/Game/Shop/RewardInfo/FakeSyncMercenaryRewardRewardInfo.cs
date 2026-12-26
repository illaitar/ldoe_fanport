// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FakeSyncMercenaryRewardRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class FakeSyncMercenaryRewardRewardInfo : RewardInfo<FakeSyncMercenaryReward>
    {
        // PORTED_RVA: 0x48c7b50
        public FakeSyncMercenaryRewardRewardInfo(GameManager manager, FakeSyncMercenaryReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c7bb4
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            string id = _reward.Id;
            if (!_manager.References.NewMercenariesDescription.Mercenaries.TryGetValue(id, out NewMercenaryDescription mercDesc))
            {
                throw new Exception("There is no mercenary description. Id " + id);
            }

            SingleRewardInfo info = new SingleRewardInfo(id, mercDesc.Icon, 1.0, mercDesc.Name, mercDesc.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Mercenary);
            _rewardInfo.Add(info);
        }
    }
}
