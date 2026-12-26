// PORTED_CLASS: Assets.Core.Models.Builder.CookingWorkbench.CookingRulesDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.CookingWorkbench
{
    public class CookingRulesDescription
    {
        // PORTED_RVA: 0x5edaa50
        public string RequiredTag { get; }
        // PORTED_RVA: 0x5edaa58
        public int DefaultStackCookingTime { get; }
        // PORTED_RVA: 0x5edaa60
        public IDictionary<string, int> CookingTime { get; }
        // PORTED_RVA: 0x5edaa68
        public string CookableStackTag { get; }
        // PORTED_RVA: 0x5edaa70
        public string TakeableDishTag { get; }
        // PORTED_RVA: 0x5edaa78
        public string BadDefaultRecipe { get; }
        // PORTED_RVA: 0x5edaa80
        public string GoodDefaultRecipe { get; }
        // PORTED_RVA: 0x5edaa88
        public List<HashSet<string>> FishGroups { get; }
        // PORTED_RVA: 0x5edaa90
        public IDictionary<string, object> RecipeTypes { get; }

        // PORTED_RVA: 0x5edaa98
        public CookingRulesDescription(IDictionary<string, object> descrNode)
        {
            RequiredTag = descrNode.GetString("required_tag", string.Empty);
            BadDefaultRecipe = descrNode.GetString("bad_default_recipe", string.Empty);
            GoodDefaultRecipe = descrNode.GetString("good_default_recipe", string.Empty);
            CookableStackTag = descrNode.GetString("cookable_stack_tag", string.Empty);
            TakeableDishTag = descrNode.GetString("takeable_dish_tag", string.Empty);
            DefaultStackCookingTime = descrNode.GetInt("default_cooking_time", 0);
            CookingTime = descrNode.GetNode("cooking_time").ToIntDictionary();
            FishGroups = descrNode.GetListHashSetString("fish_groups");
            RecipeTypes = RawNodeDetacher.DetachRawNode(descrNode.GetNode("recipe_types"));
        }
    }
}
