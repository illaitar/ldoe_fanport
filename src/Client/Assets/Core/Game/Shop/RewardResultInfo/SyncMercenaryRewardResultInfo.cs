// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncMercenaryRewardResultInfo
using System;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncMercenaryRewardResultInfo : RewardResultInfo<SyncMercenaryRewardResult>
    {
        // PORTED_RVA: 0x48c23ac
        public SyncMercenaryRewardResultInfo(GameManager manager, SyncMercenaryRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c240c
        protected override void BuildRewardResultInfo()
        {
            string mercenaryId = _rewardResult.MercenaryId;
            if (!_manager.References.NewMercenariesDescription.Mercenaries.TryGetValue(mercenaryId, out NewMercenaryDescription mercenaryDescription))
            {
                throw new Exception("There is no mercenary description. Id " + mercenaryId);
            }
            SingleRewardResultInfo info = new SingleRewardResultInfo(mercenaryId, mercenaryDescription.Icon, 1.0, mercenaryDescription.Name, mercenaryDescription.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Mercenary);
            _rewardResultInfo.Add(info);
        }
    }
}
