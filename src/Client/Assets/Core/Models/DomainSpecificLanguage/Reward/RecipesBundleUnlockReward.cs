// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RecipesBundleUnlockReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RecipesBundleUnlockReward : Reward
    {
        // PORTED_RVA: 0x47105c4
        public List<string> Recipes { get; }

        // PORTED_RVA: 0x47105cc
        public RecipesBundleUnlockReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Recipes = descrNode.GetStringList("recipes");
        }

        // PORTED_RVA: 0x4710640
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            for (int i = 0; i < Recipes.Count; i++)
            {
                RecipeDescription description = entity.Context.References.Recipes[Recipes[i]];
                entity.Get<IResearches>("researches")[description.Research].Discover(entity);
            }

            return new EmptyRewardResult(Type);
        }
    }
}
