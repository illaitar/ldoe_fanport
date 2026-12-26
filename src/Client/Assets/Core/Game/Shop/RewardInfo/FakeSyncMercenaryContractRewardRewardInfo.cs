// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FakeSyncMercenaryContractRewardRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.SyncRewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class FakeSyncMercenaryContractRewardRewardInfo : RewardInfo<FakeSyncMercenaryContractReward>
    {
        // PORTED_RVA: 0x48c7840
        public FakeSyncMercenaryContractRewardRewardInfo(GameManager manager, FakeSyncMercenaryContractReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c78a4
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            string id = _reward.Id;
            if (!_manager.References.NewMercenariesDescription.Contracts.TryGetValue(id, out NewMercenaryContractDescription contractDesc))
            {
                throw new Exception("There is no contract description. Id " + id);
            }

            double amount = _reward.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(id, contractDesc.Icon, amount, contractDesc.Name, contractDesc.Description);
            info.SetMercenaryRewardType(MercenaryRewardType.Contract);
            _rewardInfo.Add(info);
        }
    }
}
