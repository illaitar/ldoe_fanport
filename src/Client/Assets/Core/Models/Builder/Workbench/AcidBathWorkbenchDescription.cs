// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.AcidBathWorkbenchDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class AcidBathWorkbenchDescription : WorkbenchDescription
    {
        public Dictionary<string, int> RecipeAcidCount { get; }
        public string FilterInventory { get; }

        // PORTED_RVA: 0x5e785ec
        public AcidBathWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RecipeAcidCount = new Dictionary<string, int>();
            IDictionary<string, object> recipeAcidCountNode = descrNode.GetNode("recipe_acid_count");
            foreach (string key in recipeAcidCountNode.Keys)
            {
                RecipeAcidCount.Add(key, recipeAcidCountNode.GetInt(key));
            }
            FilterInventory = descrNode.GetString("filter_inventories");
        }
    }
}
