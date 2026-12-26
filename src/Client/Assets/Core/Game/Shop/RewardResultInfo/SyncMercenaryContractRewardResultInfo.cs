// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncMercenaryContractRewardResultInfo
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncMercenaryContractRewardResultInfo : RewardResultInfo<SyncMercenaryContractRewardResult>
    {
        // PORTED_RVA: 0x48c21e0
        public SyncMercenaryContractRewardResultInfo(GameManager manager, SyncMercenaryContractRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c2240
        protected override void BuildRewardResultInfo()
        {
            string mercenaryContractId = _rewardResult.MercenaryContractId;
            if (!_manager.References.NewMercenariesDescription.Contracts.TryGetValue(mercenaryContractId, out NewMercenaryContractDescription contractDescription))
            {
                return;
            }
            SingleRewardResultInfo info = new SingleRewardResultInfo(mercenaryContractId, contractDescription.Icon, 1.0, contractDescription.Name, contractDescription.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Contract);
            _rewardResultInfo.Add(info);
        }
    }
}
