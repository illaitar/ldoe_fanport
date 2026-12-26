// PORTED_CLASS: Assets.Core.Models.Recipe.RecipeDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Recipe.ServerAdapter;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.Recipe
{
    public class RecipeDescription : global::Assets.Core.Models.Description.Description
    {
        public readonly IRequirement Requirement;
        public readonly IPrice Price;
        public readonly IReward Reward;
        public readonly IReward LocationReward;
        public readonly RecipeBuyButtonDescription BuyRecipe;
        public readonly string CraftFailTerm;
        private readonly IServerRecipeAdapter _serverAdapter;

        public IRequirement LimitRequirement { get; }
        public ILabel LimitLabel { get; }
        public string Research { get; }

        // PORTED_RVA: 0x5c46178
        public bool IsRequireServerCheck => !(_serverAdapter is VoidServerRecipeAdapter);

        // PORTED_RVA: 0x5c461f4
        public RecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Research = descrNode.GetString("research");
            Requirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("requirement"));
            LimitRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("limit_requirement"));
            LimitLabel = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("limit_label", string.Empty));
            Price = BuildTypedDescription<IPrice>(descrNode.GetNode("price"));
            Reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
            LocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("location_reward"));
            _serverAdapter = BuildTypedDescription<IServerRecipeAdapter>(descrNode.TryGetNode("server_adapter"));
            CraftFailTerm = descrNode.GetString("craft_fail_term", "sync_error_reload_description");
            BuyRecipe = new RecipeBuyButtonDescription(descrNode.TryGetNode("buy_recipe"));
        }

        // PORTED_RVA: 0x5c46610
        public bool Check(Player player)
        {
            return Requirement.Check(player) && Price.Check(player);
        }

        // PORTED_RVA: 0x5c46754
        public async IAwaiter<IEither<IValue, IValue>> Make(Player player, LocationModel location, int count)
        {
            IEither<IValue, IValue> result = await _serverAdapter.CraftOnServer(player.Context, Id);
            if (!result.IsLeft)
            {
                Price.Pay(player, null, count);
                for (int i = 0; i < count; i++)
                {
                    Reward.Award(player);
                    if (location != null)
                    {
                        LocationReward.Award(location);
                    }
                }

                TrySendGasolineUseAnalytics(player);
            }

            return result;
        }

        // PORTED_RVA: 0x5c46864
        private void TrySendGasolineUseAnalytics(Player player)
        {
            if (!(Price is InventoryStacksPrice stacksPrice))
            {
                return;
            }

            foreach ((string stackId, IntPrivate amount) in stacksPrice.Stacks)
            {
                if (player.References.InventoryStacks[stackId].Tags.Contains("transport_fuel"))
                {
                    player.Context.AnalyticsManager.SendGasolineUseOnCraft(Id, amount.GetValue());
                }
            }
        }
    }
}
