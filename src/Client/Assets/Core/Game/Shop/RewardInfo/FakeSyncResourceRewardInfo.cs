// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.FakeSyncResourceRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class FakeSyncResourceRewardInfo : RewardInfo<FakeSyncResourceReward>
    {
        // PORTED_RVA: 0x48c8094
        public FakeSyncResourceRewardInfo(GameManager manager, FakeSyncResourceReward reward)
            : base(manager, reward)
        {
        }

        // PORTED_RVA: 0x48c80f8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (!_manager.References.ServerResourceViewDescriptions.ContainsKey(_reward.ResourceId))
            {
                return;
            }

            ServerResourceViewDescription desc = _manager.References.ServerResourceViewDescriptions[_reward.ResourceId];
            double amount = _reward.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
            SingleRewardInfo info = new SingleRewardInfo(desc.Id, desc.Icon, amount, desc.Name, desc.Description, desc.Material, true, desc.AmountFormatter);
            info.SetViewId(_reward.ViewId);
            info.SetGlow(_reward.AdditionalData.GetBool("is_glow", false));
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            _rewardInfo.Add(info);
        }
    }
}
