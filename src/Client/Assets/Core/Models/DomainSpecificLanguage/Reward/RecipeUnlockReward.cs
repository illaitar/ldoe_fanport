// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RecipeUnlockReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RecipeUnlockReward : Reward
    {
        // PORTED_RVA: 0x4710270
        public string Recipe { get; }

        // PORTED_RVA: 0x4710278
        public RecipeUnlockReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Recipe = descrNode.GetString("recipe", "");
        }

        // PORTED_RVA: 0x4710304
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            RecipeDescription description = entity.Context.References.Recipes[Recipe];
            entity.Get<IResearches>("researches")[description.Research].Discover(entity);
            return new EmptyRewardResult(Type);
        }
    }
}
