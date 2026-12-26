// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.TraderRecipeReward
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Trader;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class TraderRecipeReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly List<string> _recipeList;
        private readonly string _traderName;
        private readonly int _variationsCount;
        private readonly string _randomId;

        public IReadOnlyList<string> RecipeList
        {
            // PORTED_RVA: 0x4733254
            get => _recipeList;
        }

        // PORTED_RVA: 0x473325c
        public TraderRecipeReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _recipeList = descrNode.GetStringList("recipe");
            _traderName = descrNode.GetString("trader_name", "common");
            _variationsCount = descrNode.GetInt("recipe_variation_count", -1);
            _randomId = descrNode.GetString("random", "traders_random");
        }

        // PORTED_RVA: 0x47333a8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IPlayerTraderModel trader = entity.Get<PlayerTraderModels>("traders").GetTrader(_traderName);
            IEnumerable<string> recipes = _variationsCount == -1
                ? (IEnumerable<string>)_recipeList
                : _recipeList.GetRandomElements(_variationsCount, entity.Context.Player.RandomModels.GetValueOrDefault(_randomId));
            int index = 0;
            foreach (string recipeId in recipes)
            {
                ITraderRecipeDescription description = entity.Context.References.TraderRecipes[recipeId];
                index++;
                trader.AddRecipe(description, index == _variationsCount);
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4733984
        protected override void ValidateOnBuild(IDictionary<string, object> descrNode)
        {
            descrNode.ContainsKey("trader_name");
        }

        // PORTED_RVA: 0x4733a40
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (string.IsNullOrEmpty(_traderName))
            {
                logFunc(this, "trader_name is empty");
                return false;
            }

            return true;
        }
    }
}
