// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.MercenaryContractSyncRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Models.Rewards;

namespace Assets.Core.Game.SyncRewardInfo
{
    public class MercenaryContractSyncRewardInfo : SyncRewardInfo<MercenaryContractReward>
    {
        // PORTED_RVA: 0x480bb84
        public MercenaryContractSyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, MercenaryContractReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480bbf4
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            yield return new SyncMercenaryContractRewardResult(_reward.MercenaryContractId);
        }

        // PORTED_RVA: 0x480bca8
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            string mercenaryContractId = _reward.MercenaryContractId;
            if (!_context.References.NewMercenariesDescription.Contracts.TryGetValue(mercenaryContractId, out NewMercenaryContractDescription contractDescription))
            {
                throw new Exception("There is no contract description. Id " + mercenaryContractId);
            }

            SingleRewardInfo info = new SingleRewardInfo(
                mercenaryContractId,
                contractDescription.Icon,
                1.0,
                contractDescription.Name,
                contractDescription.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Contract);
            yield return info;
        }
    }
}
