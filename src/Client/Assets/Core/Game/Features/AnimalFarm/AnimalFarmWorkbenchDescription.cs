// PORTED_CLASS: Assets.Core.Game.Features.AnimalFarm.AnimalFarmWorkbenchDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Workbench;
using Extensions;

namespace Assets.Core.Game.Features.AnimalFarm
{
    public class AnimalFarmWorkbenchDescription : WorkbenchDescription
    {
        // PORTED_RVA: 0x48713b4
        public string FeedItemId { get; }

        // PORTED_RVA: 0x48713bc
        public int RequiredSeeds { get; }

        // PORTED_RVA: 0x48713c4
        public int SpawnLimit { get; }

        // PORTED_RVA: 0x48713cc
        public HashSet<string> SpawnAvatarIds { get; }

        // PORTED_RVA: 0x48713d4
        public string CooldownRecipeId { get; }

        // PORTED_RVA: 0x48713dc
        public string SpawnRecipeId { get; }

        // PORTED_RVA: 0x48713e4
        public string AnalyticsLabel { get; }

        // PORTED_RVA: 0x486a1e4
        public AnimalFarmWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            FeedItemId = descrNode.GetString("feed_item_id", string.Empty);
            RequiredSeeds = Math.Max(1, descrNode.GetInt("required_seeds", 1));
            SpawnLimit = Math.Max(1, descrNode.GetInt("spawn_limit", 1));
            SpawnAvatarIds = new HashSet<string>();
            AddAvatarIdIfNotEmpty(SpawnAvatarIds, descrNode.GetString("spawn_avatar_id", string.Empty));
            string defaultRecipe = Recipes.Keys.FirstOrDefault() ?? string.Empty;
            CooldownRecipeId = descrNode.GetString("cooldown_recipe_id", defaultRecipe);
            SpawnRecipeId = descrNode.GetString("spawn_recipe_id", defaultRecipe);
            AnalyticsLabel = descrNode.GetString("analytics_label", string.Empty);
        }

        // PORTED_RVA: 0x486a5a8
        protected static void AddAvatarIdIfNotEmpty(ICollection<string> avatarIds, string avatarId)
        {
            if (!string.IsNullOrEmpty(avatarId))
            {
                avatarIds.Add(avatarId);
            }
        }
    }
}
