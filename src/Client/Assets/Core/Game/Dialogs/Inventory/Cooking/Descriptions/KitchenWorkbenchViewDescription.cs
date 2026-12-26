// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions.KitchenWorkbenchViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions
{
    public class KitchenWorkbenchViewDescription
    {
        // PORTED_RVA: 0x5103980
        public string PickRecipeTerm { get; }

        // PORTED_RVA: 0x5103988
        public string RecipeLockedTerm { get; }

        // PORTED_RVA: 0x5103990
        public string WorkbenchInProcessTerm { get; }

        // PORTED_RVA: 0x5103998
        public string FoodEffectTerm { get; }

        // PORTED_RVA: 0x51039a0
        public string SuccessChanceTerm { get; }

        // PORTED_RVA: 0x51039a8
        public string SuccessTerm { get; }

        // PORTED_RVA: 0x51039b0
        public string FailTerm { get; }

        // PORTED_RVA: 0x51039b8
        public string SpiceShopCategory { get; }

        // PORTED_RVA: 0x50f7740
        public KitchenWorkbenchViewDescription(IDictionary<string, object> descrNode)
        {
            PickRecipeTerm = descrNode.GetString("pick_recipe_term", string.Empty);
            RecipeLockedTerm = descrNode.GetString("recipe_locked_term", string.Empty);
            WorkbenchInProcessTerm = descrNode.GetString("workbench_in_process_term", string.Empty);
            SuccessChanceTerm = descrNode.GetString("success_chance_term", string.Empty);
            FoodEffectTerm = descrNode.GetString("food_effect_term", string.Empty);
            SuccessTerm = descrNode.GetString("success_term", string.Empty);
            FailTerm = descrNode.GetString("fail_term", string.Empty);
            SpiceShopCategory = descrNode.GetString("spice_shop_category", string.Empty);
        }
    }
}
