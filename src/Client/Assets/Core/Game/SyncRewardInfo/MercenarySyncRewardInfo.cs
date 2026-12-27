// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.MercenarySyncRewardInfo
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
    public class MercenarySyncRewardInfo : SyncRewardInfo<MercenaryReward>
    {
        // PORTED_RVA: 0x480c1a8
        public MercenarySyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, MercenaryReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480c218
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            yield return new SyncMercenaryRewardResult(_reward.MercenaryId);
        }

        // PORTED_RVA: 0x480c2cc
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            string mercenaryId = _reward.MercenaryId;
            if (!_context.References.NewMercenariesDescription.Mercenaries.TryGetValue(mercenaryId, out NewMercenaryDescription mercenaryDescription))
            {
                throw new Exception("There is no mercenary description. Id " + mercenaryId);
            }

            SingleRewardInfo info = new SingleRewardInfo(
                mercenaryId,
                mercenaryDescription.Icon,
                1.0,
                mercenaryDescription.Name,
                mercenaryDescription.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Mercenary);
            yield return info;
        }
    }
}
