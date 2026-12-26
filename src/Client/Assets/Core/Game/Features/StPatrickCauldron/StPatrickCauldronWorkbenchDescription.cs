// PORTED_CLASS: Assets.Core.Game.Features.StPatrickCauldron.StPatrickCauldronWorkbenchDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;
using Assets.Core.Models.Builder.Workbench;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Game.Features.StPatrickCauldron
{
    public sealed class StPatrickCauldronWorkbenchDescription : WorkbenchDescription
    {
        public readonly struct RewardLevelInfo
        {
            public readonly int Level;
            public readonly string RecipeId;
            public readonly int UpgradeTime;
            public readonly int UpgradeCost;

            // PORTED_RVA: 0x485e820
            public RewardLevelInfo(int level, string recipeId, int upgradeTime, int upgradeCost)
            {
                Level = level;
                RecipeId = recipeId;
                UpgradeTime = upgradeTime;
                UpgradeCost = upgradeCost;
            }
        }

        // PORTED_RVA: 0x485e0d4
        public int RequiredPoints { get; }

        // PORTED_RVA: 0x485e0dc
        public string ItemsGroupViewId { get; }

        // PORTED_RVA: 0x485e0e4
        public string RecipeLevelUpItemId { get; }

        // PORTED_RVA: 0x485e0ec
        public RewardLevelInfo[] RewardLevels { get; }

        // PORTED_RVA: 0x485e0f4
        public string UpgradeMode { get; }

        // PORTED_RVA: 0x485b3b0
        public int MaxPoints => Math.Max(0, RequiredPoints * 2);

        // PORTED_RVA: 0x485b410
        public int MaxRewardLevel => Math.Max(0, RewardLevels.Length - 1);

        // PORTED_RVA: 0x485e0fc
        public StPatrickCauldronWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RequiredPoints = descrNode.GetInt("required_points", 0);
            ItemsGroupViewId = descrNode.GetString("items_group_view_id", string.Empty);
            UpgradeMode = descrNode.GetString("upgrade_mode", "always");
            RecipeLevelUpItemId = descrNode.GetString("recipe_level_up_item", string.Empty);

            List<int> prices = descrNode.GetIntList("recipe_level_up_prices");
            IDictionary<string, int> recipes = descrNode.GetDictionaryStringInt("recipes");
            List<RewardLevelInfo> levels = new List<RewardLevelInfo>(recipes.Count);
            int levelIndex = 0;
            foreach (KeyValuePair<string, int> recipe in recipes)
            {
                int cost = levelIndex < prices.Count ? prices[levelIndex] : -1;
                levels.Add(new RewardLevelInfo(levelIndex, recipe.Key, recipe.Value, cost));
                levelIndex++;
            }

            RewardLevels = levels.OrderBy(x => x.Level).ToArray();
        }

        // PORTED_RVA: 0x485df58
        public string GetRecipeIdForLevel(int rewardLevel)
        {
            if (RewardLevels == null || RewardLevels.Length == 0)
            {
                return string.Empty;
            }

            int clampedLevel = Math.Clamp(rewardLevel, 0, RewardLevels.Length - 1);
            return RewardLevels[clampedLevel].RecipeId ?? string.Empty;
        }

        // PORTED_RVA: 0x485b858
        public bool CanUpgradeLevel(int currentLevel)
        {
            return RewardLevels != null && RewardLevels.Length != 0 && currentLevel < RewardLevels.Length - 1;
        }

        // PORTED_RVA: 0x485b9f8
        public int GetUpgradeCostToNextLevel(int currentLevel)
        {
            if (RewardLevels == null || RewardLevels.Length == 0 || currentLevel >= RewardLevels.Length - 1)
            {
                return 0;
            }

            return RewardLevels[currentLevel].UpgradeCost;
        }

        // PORTED_RVA: 0x485ad40
        public IDictionary<string, int> GetItems(References references)
        {
            IList<IDictionary<string, object>> groups = references.ContentViews[ItemsGroupViewId].ParamsNode.GetNodeList("groups");
            Dictionary<string, int> result = new Dictionary<string, int>();
            foreach (IDictionary<string, object> groupNode in groups)
            {
                FishGroupInfoDescription groupDesc = new FishGroupInfoDescription(string.Empty, groupNode);
                foreach (KeyValuePair<string, int> item in groupDesc.Items)
                {
                    if (!result.ContainsKey(item.Key))
                    {
                        result.Add(item.Key, item.Value);
                    }
                }
            }

            return result;
        }
    }
}
