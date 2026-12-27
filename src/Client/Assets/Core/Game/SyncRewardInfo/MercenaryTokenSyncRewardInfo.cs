// PORTED_CLASS: Assets.Core.Game.SyncRewardInfo.MercenaryTokenSyncRewardInfo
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
    public class MercenaryTokenSyncRewardInfo : SyncRewardInfo<MercenaryTokenReward>
    {
        // PORTED_RVA: 0x480c7d0
        public MercenaryTokenSyncRewardInfo(global::Assets.Core.Models.Entity.EntityContext context, MercenaryTokenReward reward, IArguments innerArguments = default)
            : base(context, reward, innerArguments ?? context.Arguments)
        {
        }

        // PORTED_RVA: 0x480c840
        public override IEnumerable<IRewardResult> GetRewardResults()
        {
            yield return new SyncMercenaryTokenRewardResult(_reward.TokenId, _reward.Amount);
        }

        // PORTED_RVA: 0x480c8f4
        protected override IEnumerable<SingleRewardInfo> BuildRewardInfo()
        {
            string tokenId = _reward.TokenId;
            if (!_context.References.NewMercenariesDescription.Tokens.TryGetValue(tokenId, out NewMercenaryTokenDescription tokenDescription))
            {
                throw new Exception("There is no token description. Id " + tokenId);
            }

            SingleRewardInfo info = new SingleRewardInfo(
                tokenId,
                tokenDescription.Icon,
                _reward.Amount,
                tokenDescription.Name,
                tokenDescription.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Token);
            yield return info;
        }
    }
}
