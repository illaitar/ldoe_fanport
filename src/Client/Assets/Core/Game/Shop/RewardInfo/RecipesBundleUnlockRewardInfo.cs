// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RecipesBundleUnlockRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RecipesBundleUnlockRewardInfo : RewardInfo<RecipesBundleUnlockReward>
    {
        // PORTED_RVA: 0x48ccf84
        public RecipesBundleUnlockRewardInfo(GameManager manager, RecipesBundleUnlockReward reward, IArguments innerArguments = default)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48ccff4
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            if (unfold)
            {
                BuildUnfoldedInfo();
            }
            else
            {
                BuildFoldedInfo();
            }
        }

        // PORTED_RVA: 0x48cd000
        private void BuildUnfoldedInfo()
        {
            for (int i = 0; i < _reward.Recipes.Count; i++)
            {
                string recipeId = _reward.Recipes[i];
                RecipeDescription recipe = _manager.References.Recipes[recipeId];
                RecipeViewDescription view = _manager.References.RecipesView[recipeId];
                IResearch research = _manager.Player.Researches[recipe.Research];
                SingleRewardInfo info = new SingleRewardInfo(
                    recipeId,
                    view.StackViewDescription.Sprite,
                    1.0,
                    view.StackViewDescription.Name,
                    view.StackViewDescription.Description);
                info.SetPreview3D(view.Preview);
                info.SetClaimed(research.Discovered);
                info.SetRewardType(RewardType.BluePrint);
                _rewardInfo.Add(info);
            }
        }

        // PORTED_RVA: 0x48cd2e0
        private void BuildFoldedInfo()
        {
            string recipeId = _reward.Recipes[0];
            RecipeDescription recipe = _manager.References.Recipes[recipeId];
            RecipeViewDescription view = _manager.References.RecipesView[recipeId];
            IResearch research = _manager.Player.Researches[recipe.Research];
            SingleRewardInfo info = new SingleRewardInfo(
                recipeId,
                view.StackViewDescription.Sprite,
                1.0,
                view.StackViewDescription.Name,
                view.StackViewDescription.Description);
            info.SetPreview3D(view.Preview);
            info.SetClaimed(research.Discovered);
            info.SetRewardType(RewardType.BluePrintBundle);
            info.SetAdditionalData(new Dictionary<string, object> { { "recipes", _reward.Recipes } });
            _rewardInfo.Add(info);
        }
    }
}
