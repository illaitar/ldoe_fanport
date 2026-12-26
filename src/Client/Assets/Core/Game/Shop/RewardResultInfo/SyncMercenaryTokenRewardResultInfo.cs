// PORTED_CLASS: Assets.Core.Game.Shop.RewardResultInfo.SyncMercenaryTokenRewardResultInfo
using System;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;

namespace Assets.Core.Game.Shop.RewardResultInfo
{
    public class SyncMercenaryTokenRewardResultInfo : RewardResultInfo<SyncMercenaryTokenRewardResult>
    {
        // PORTED_RVA: 0x48c25d0
        public SyncMercenaryTokenRewardResultInfo(GameManager manager, SyncMercenaryTokenRewardResult rewardResult)
            : base(manager, rewardResult)
        {
        }

        // PORTED_RVA: 0x48c2630
        protected override void BuildRewardResultInfo()
        {
            string mercenaryTokenId = _rewardResult.MercenaryTokenId;
            if (!_manager.References.NewMercenariesDescription.Tokens.TryGetValue(mercenaryTokenId, out NewMercenaryTokenDescription tokenDescription))
            {
                throw new Exception("There is no token description. Id " + mercenaryTokenId);
            }
            SingleRewardResultInfo info = new SingleRewardResultInfo(mercenaryTokenId, tokenDescription.Icon, _rewardResult.Amount, tokenDescription.Name, tokenDescription.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Token);
            _rewardResultInfo.Add(info);
        }
    }
}
