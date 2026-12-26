// PORTED_CLASS: Assets.Core.Models.Trader.TraderDescription
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Extensions;

namespace Assets.Core.Models.Trader
{
    public sealed class TraderDescription : Description.Description, ITraderDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x5b99270
        private static readonly IReadOnlyList<IRequirement> EmptyRequirements = Array.Empty<IRequirement>();

        private readonly List<string> _recipeIds = new List<string>();
        private readonly Dictionary<string, List<IRequirement>> _recipeRequirements = new Dictionary<string, List<IRequirement>>();

        // PORTED_RVA: 0x5b98560
        public IReward RecipeReward { get; }

        // PORTED_RVA: 0x5b98568
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5b98570
        public string ResetGlobalTimerId { get; }

        // PORTED_RVA: 0x5b98578
        public string MessageTerm { get; }

        // PORTED_RVA: 0x5b98580
        public string TraderNameTerm { get; }

        // PORTED_RVA: 0x5b98588
        public bool HasTimer { get; }

        // PORTED_RVA: 0x5b98590
        public int RewardBuyLimitCount { get; }

        // PORTED_RVA: 0x5b98598
        public bool IsInfinityReward { get; }

        // PORTED_RVA: 0x5b985a0
        public bool ShowLockedRecipes { get; }

        // PORTED_RVA: 0x5b985a8
        public IReadOnlyList<string> RecipeIds => _recipeIds;

        // PORTED_RVA: 0x5b985b0
        public IRequirement ReloadAfterBuyRequirement { get; }

        // PORTED_RVA: 0x5b985b8
        public TraderDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RecipeReward = BuildTypedDescription<IReward>(descrNode.GetNode("recipe_reward"));
            AnalyticsCategory = descrNode.GetString("analytics_category");
            MessageTerm = descrNode.GetString("message_term");
            TraderNameTerm = descrNode.GetString("trader_name_term");
            RewardBuyLimitCount = descrNode.GetInt("reward_buy_limit_count");
            IsInfinityReward = descrNode.GetBool("is_infinity_reward");
            ShowLockedRecipes = descrNode.GetBool("show_locked_recipes");
            if (descrNode.ContainsKey("reset_global_timer_id"))
            {
                HasTimer = true;
                ResetGlobalTimerId = descrNode.GetString("reset_global_timer_id");
            }
            else
            {
                HasTimer = false;
            }
            ReloadAfterBuyRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("reload_after_buy_requirement", Consts.FalseRequirementNode));
            if (ShowLockedRecipes)
            {
                CollectRecipes(RecipeReward, new List<IRequirement>());
            }
        }

        // PORTED_RVA: 0x5b991cc
        public IReadOnlyList<IRequirement> GetRecipeRequirements(string recipeId)
        {
            if (_recipeRequirements.TryGetValue(recipeId, out List<IRequirement> requirements))
            {
                return requirements;
            }
            return EmptyRequirements;
        }

        // PORTED_RVA: 0x5b98a14
        private void CollectRecipes(IReward reward, List<IRequirement> requirements)
        {
            if (reward is CompositeReward compositeReward)
            {
                foreach (IReward subReward in compositeReward.Rewards)
                {
                    CollectRecipes(subReward, requirements);
                }
            }
            else if (reward is RequirementReward requirementReward)
            {
                requirements.Add(requirementReward.Requirement);
                CollectRecipes(requirementReward.Reward, requirements);
                requirements.RemoveAt(requirements.Count - 1);
            }
            else if (reward is TraderRecipeReward traderRecipeReward)
            {
                foreach (string recipeId in traderRecipeReward.RecipeList)
                {
                    if (!_recipeRequirements.ContainsKey(recipeId))
                    {
                        _recipeIds.Add(recipeId);
                        _recipeRequirements.Add(recipeId, new List<IRequirement>(requirements));
                    }
                }
            }
        }
    }
}
