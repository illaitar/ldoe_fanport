// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Workbench.ServerAdapter;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Shop.ShopRedirect;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class WorkbenchDescription : TypedDescription, IWorkbenchDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5ea693c
        public string InputInventory { get; }

        // PORTED_RVA: 0x5ea6944
        public string OutputInventory { get; }

        // PORTED_RVA: 0x5ea694c
        public IDictionary<string, IAmount> Recipes { get; }

        // PORTED_RVA: 0x5ea6954
        public IDictionary<string, FreeSkipDescription> FreeSkips { get; }

        // PORTED_RVA: 0x5ea695c
        public bool UseSyncResources { get; }

        // PORTED_RVA: 0x5ea6964
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x5ea696c
        public string AnalyticsSkipAction { get; }

        // PORTED_RVA: 0x5ea6974
        public string AnalyticsTakeAction { get; }

        // PORTED_RVA: 0x5ea697c
        public string ServerAdapterType { get; }

        // PORTED_RVA: 0x5ea6984
        public IAmount RecipesTimeModifier { get; }

        // PORTED_RVA: 0x5ea698c
        public bool SkipByAdsPossibility { get; }

        // PORTED_RVA: 0x5ea6994
        public bool SkipByCoinsPossibility { get; }

        // PORTED_RVA: 0x5ea699c
        public bool SendTookAnalytics { get; }

        // PORTED_RVA: 0x5ea69a4
        public bool SendCraftAnalytics { get; }

        // PORTED_RVA: 0x5ea69ac
        public string SkipByAdsAction { get; }

        // PORTED_RVA: 0x5ea69b4
        public WorkbenchSendRecipeAnalyticsDescription SendRecipeAnalyticsDescription { get; }

        // PORTED_RVA: 0x5ea69bc
        public bool Owned { get; }

        // PORTED_RVA: 0x5ea69c4
        public bool RecipeUnlockNotify { get; }

        // PORTED_RVA: 0x5ea69cc
        public string RecipeUnlockAnalyticsCategory { get; }

        // PORTED_RVA: 0x5ea69d4
        public string RecipesListDialogAnalyticsCategory { get; }

        // PORTED_RVA: 0x5ea69dc
        public bool RecipeFavoritesEnabled { get; }

        // PORTED_RVA: 0x5ea69e4
        public bool RecipeSelectEnabled { get; }

        // PORTED_RVA: 0x5ea69ec
        public ShopRedirectDescription LockedRecipeShopRedirect { get; }

        // PORTED_RVA: 0x5ea69f4
        public bool UpgradeOnLocked { get; }

        // PORTED_RVA: 0x5ea69fc
        public string RecipeInventoriesGetterId { get; }

        // PORTED_RVA: 0x5ea6a04
        public IList<RecipeFilterDescription> RecipeFilters { get; }

        // PORTED_RVA: 0x5e99b74
        public WorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InputInventory = descrNode.GetString("input_inventory", string.Empty);
            OutputInventory = descrNode.GetString("output_inventory", string.Empty);

            Recipes = new Dictionary<string, IAmount>();
            IDictionary<string, object> recipesNode = descrNode.GetNode("recipes");
            foreach (string key in recipesNode.Keys)
            {
                IAmount amount = FactoryManager.Factory.Build<IAmount>(
                    new object[] { recipesNode.GetValue(key, (object)0) });
                Recipes.Add(key, amount);
            }

            FreeSkips = new Dictionary<string, FreeSkipDescription>();
            IDictionary<string, object> freeSkipsNode = descrNode.TryGetNode("free_skips");
            foreach (KeyValuePair<string, object> kvp in freeSkipsNode)
            {
                FreeSkips[kvp.Key] = new FreeSkipDescription(
                    kvp.Key,
                    (IDictionary<string, object>)kvp.Value);
            }

            UseSyncResources = descrNode.GetBool("use_sync_resources", true);
            AnalyticsCategory = descrNode.GetString("analytics_category", "workbench");
            AnalyticsSkipAction = descrNode.GetString("analytics_skip_action", "skip");
            AnalyticsTakeAction = descrNode.GetString("analytics_take_action", "take");
            SkipByAdsPossibility = descrNode.GetBool("can_skip_by_ads", true);
            SkipByCoinsPossibility = descrNode.GetBool("can_skip_by_coins", true);
            SendTookAnalytics = descrNode.GetBool("send_took_analytics", true);
            SendCraftAnalytics = descrNode.GetBool("send_craft_analytics", false);
            SkipByAdsAction = descrNode.GetString("skip_by_ads_action", string.Empty);
            RecipesTimeModifier = BuildTypedDescription<IAmount>(
                descrNode.GetValue("recipes_time_modifier", (object)1));
            ServerAdapterType = descrNode.TryGetNode("server_adapter").GetString("type", string.Empty);

            if (descrNode.ContainsKey("recipe_analytics"))
            {
                SendRecipeAnalyticsDescription = new WorkbenchSendRecipeAnalyticsDescription(
                    descrNode.GetNode("recipe_analytics"));
            }

            Owned = descrNode.GetBool("owned", false);
            RecipeUnlockNotify = descrNode.GetBool("recipe_unlock_notify", false);
            RecipeUnlockAnalyticsCategory = descrNode.GetString("recipe_unlock_analytics_category", string.Empty);
            RecipesListDialogAnalyticsCategory = descrNode.GetString("recipes_list_dialog_analytics_category", string.Empty);
            RecipeFavoritesEnabled = descrNode.GetBool("recipe_favorites_enabled", false);
            RecipeSelectEnabled = descrNode.GetBool("recipe_select_enabled", true);

            IDictionary<string, object> lockedRedirectNode = descrNode.TryGetNode("locked_recipe_shop_redirect");
            LockedRecipeShopRedirect = lockedRedirectNode.Count < 1
                ? ShopRedirectDescription.Empty
                : BuildTypedDescription<ShopRedirectDescription>(lockedRedirectNode);

            UpgradeOnLocked = descrNode.GetBool("upgrade_on_locked", false);
            RecipeInventoriesGetterId = descrNode.GetString("recipe_inventories_getter", "inventories_for_recipes");

            IList<IDictionary<string, object>> filterNodes = descrNode.GetNodeList("recipe_filters");
            RecipeFilters = new List<RecipeFilterDescription>(filterNodes.Count);
            foreach (IDictionary<string, object> filterNode in filterNodes)
            {
                RecipeFilters.Add(new RecipeFilterDescription(filterNode));
            }
        }

        // PORTED_RVA: 0x5ea6b08
        public IServerWorkbenchAdapter GetBuildServerAdapter()
        {
            if (ServerAdapterType == "simple")
            {
                return new ServerWorkbenchAdapter();
            }

            return VoidServerWorkbenchAdapter.Instance;
        }
    }
}
