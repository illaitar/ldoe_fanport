// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.SetResourceAmountRewardInfoBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;
using Assets.Core.Extensions;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public abstract class SetResourceAmountRewardInfoBase<T> : RewardInfo<T> where T : IReward
    {
        // PORTED_RVA: 0x7a887b8
        protected SetResourceAmountRewardInfoBase(GameManager manager, T reward, IArguments arguments = default)
            : base(manager, reward, arguments)
        {
        }

        // PORTED_RVA: 0x7a887c8
        protected void InnerBuildRewardInfo(string resource, IAmount amountProvider)
        {
            if (!_manager.References.ResourceViewDescriptions.ContainsKey(resource))
            {
                return;
            }

            double amount = amountProvider.Generate(_manager.Player);
            ResourceViewDescription desc = _manager.References.ResourceViewDescriptions[resource];
            SingleRewardInfo info = new SingleRewardInfo(desc.Id, desc.Icon, amount, desc.Name, desc.Description, desc.Material, true, desc.AmountFormatter);
            info.SetViewId(_reward.ViewId);
            info.SetGlow(_reward.AdditionalData.GetBool("is_glow", false));
            info.SetRarity(_reward.AdditionalData.GetInt("rarity_state", 0));
            info.SetWeight(_reward.AdditionalData.GetInt("weight", 0));
            _rewardInfo.Add(info);
        }
    }
}
