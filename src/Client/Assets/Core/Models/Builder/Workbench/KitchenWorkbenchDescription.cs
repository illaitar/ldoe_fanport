// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.KitchenWorkbenchDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class KitchenWorkbenchDescription : WorkbenchDescription
    {
        public int InputCellsAmount { get; }
        public string FailRewardStack { get; }
        public string RandomModelId { get; }
        public string InventoriesGetterId { get; }
        public List<(string, IAmount, bool)> CookingSpices { get; }
        public HashSet<string> CookingRecipes { get; }

        // PORTED_RVA: 0x5e8ace8
        public KitchenWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            InputCellsAmount = descrNode.GetInt("input_cells_amount");
            CookingRecipes = new HashSet<string>(Recipes.Keys);
            FailRewardStack = descrNode.GetString("fail_reward_stack");
            RandomModelId = descrNode.GetString("random");
            InventoriesGetterId = descrNode.GetString("inventories_getter");
            CookingSpices = new List<(string, IAmount, bool)>();
            foreach (IDictionary<string, object> spiceNode in descrNode.GetNodeList("cooking_spices"))
            {
                IAmount additionalChance = BuildTypedDescription<IAmount>(spiceNode.GetValue("additional_success_chance", (object)0));
                string stackId = spiceNode.GetString("stack");
                bool isPremium = spiceNode.GetBool("is_premium", false);
                CookingSpices.Add((stackId, additionalChance, isPremium));
            }
        }
    }
}
