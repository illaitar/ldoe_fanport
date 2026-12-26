// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FakeSyncMercenaryTokenRewardRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class FakeSyncMercenaryTokenRewardRewardInfo : RewardInfo<FakeSyncMercenaryTokenReward>
    {
        // PORTED_RVA: 0x48c7d8c
        public FakeSyncMercenaryTokenRewardRewardInfo(GameManager manager, FakeSyncMercenaryTokenReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c7df0
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            string id = _reward.Id;
            if (!_manager.References.NewMercenariesDescription.Tokens.TryGetValue(id, out NewMercenaryTokenDescription tokenDesc))
            {
                throw new Exception("There is no token description. Id " + id);
            }

            double amount = _reward.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(id, tokenDesc.Icon, amount, tokenDesc.Name, tokenDesc.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Token);
            _rewardInfo.Add(info);
        }
    }
}
