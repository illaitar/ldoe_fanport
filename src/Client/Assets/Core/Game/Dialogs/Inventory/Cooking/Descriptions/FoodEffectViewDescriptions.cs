// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions.FoodEffectViewDescriptions
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions
{
    public class FoodEffectViewDescriptions : DebugDictionary<string, FoodEffectViewDescription>
    {
        // PORTED_RVA: 0x50fc62c
        public FoodEffectViewDescriptions(IDictionary<string, object> node)
            : base(node.Count)
        {
            foreach (KeyValuePair<string, object> pair in node)
            {
                Add(pair.Key, new FoodEffectViewDescription(pair.Value as IDictionary<string, object>));
            }
        }
    }
}
