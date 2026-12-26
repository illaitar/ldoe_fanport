// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.CatHouseWorkbenchRecipeDescription
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.DomainSpecificLanguage.Reward.WeightReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Extensions;
using Assets.Core.Models.Randoms;

namespace Assets.Core.Models.Builder.Workbench
{
    public class CatHouseWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        // PORTED_RVA: 0x5e78fd4
        public CatHouseWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5e78fd8
        public override void AwardRecipe(IWorkbench workbench, IEntity player, IArguments arguments)
        {
            _reward.Award(workbench, arguments);
            MultiCatHouseWorkbench catHouseWorkbench = (MultiCatHouseWorkbench)workbench;
            List<(string, IWeightReward, int, int)> rewards = player.Context.Player.CatsModel.GetFeedingRewards(catHouseWorkbench);
            IRandomModel random = player.Context.Player.Get<RandomModels>("randoms")["cat_house_rewards"];
            global::Client.Models.References.References references = player.Context.References;
            foreach ((string _, IWeightReward weightReward, int chance, int rank) in rewards)
            {
                if (chance <= 0 || random.FromRange(0, 100, true) >= chance)
                {
                    continue;
                }
                if (weightReward.Reward is IResourceReward resourceReward)
                {
                    double amount = resourceReward.GetAmount(player, arguments);
                    catHouseWorkbench.AddPendingResource(resourceReward.ResourceId, amount);
                    catHouseWorkbench.AddFoundReward(rank, new AwardedReward(resourceReward.ResourceId, amount, true));
                    continue;
                }
                string stackId = weightReward.Reward.ExtractReward<IStackReward>(references).First().Stack;
                int beforeAmount = workbench.OutputInventories.GetStackAmount(stackId);
                weightReward.Reward.Award(workbench, arguments);
                int diff = workbench.OutputInventories.GetStackAmount(stackId) - beforeAmount;
                if (diff > 0)
                {
                    catHouseWorkbench.AddFoundReward(rank, new AwardedReward(stackId, diff, false));
                }
            }
        }

        // PORTED_RVA: 0x5e79d48
        private static bool TryExtractPending(IResourceReward reward, IEntity player, IArguments arguments, out string resourceId, out double amount)
        {
            if (reward is StaticResourceAmountReward staticResourceAmountReward)
            {
                resourceId = staticResourceAmountReward.ResourceId;
                amount = staticResourceAmountReward.GetAmount(player, arguments);
                return true;
            }
            if (reward is StaticResourceReward staticResourceReward)
            {
                resourceId = staticResourceReward.ResourceId;
                amount = staticResourceReward.Amount;
                return true;
            }
            resourceId = null;
            amount = 0.0;
            return false;
        }
    }
}
