// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ExperienceAmountRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class ExperienceAmountRewardInfo : RewardInfo<ExperienceAmountReward>
    {
        // PORTED_RVA: 0x48c710c
        public ExperienceAmountRewardInfo(GameManager manager, ExperienceAmountReward reward, IArguments innerArguments = default)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48c717c
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (!_manager.References.ResourceViewDescriptions.ContainsKey(_reward.ResourceId))
            {
                return;
            }

            ResourceViewDescription desc = _manager.References.ResourceViewDescriptions[_reward.ResourceId];
            double amount = _reward.GetExperienceAmountValue(_manager.Player, _manager.EntityContext.Arguments);
            _rewardInfo.Add(new SingleRewardInfo(desc.Id, desc.Icon, amount, desc.Name, desc.Description, desc.Material, true, desc.AmountFormatter));
        }
    }
}
