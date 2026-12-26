// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.RecipeUnlockRewardInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Research;

namespace Assets.Core.Game.Shop.RewardInfo
{
    public class RecipeUnlockRewardInfo : RewardInfo<RecipeUnlockReward>
    {
        // PORTED_RVA: 0x48ccc68
        public RecipeUnlockRewardInfo(GameManager manager, RecipeUnlockReward reward, IArguments innerArguments = default)
            : base(manager, reward, innerArguments)
        {
        }

        // PORTED_RVA: 0x48cccd8
        protected override void BuildRewardInfo(IArguments innerArguments, bool unfold)
        {
            RecipeDescription recipe = _manager.References.Recipes[_reward.Recipe];
            RecipeViewDescription view = _manager.References.RecipesView[_reward.Recipe];
            IResearch research = _manager.Player.Researches[recipe.Research];
            SingleRewardInfo info = new SingleRewardInfo(
                _reward.Recipe,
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
}
