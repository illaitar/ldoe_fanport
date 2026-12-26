// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions.FoodEffectViewDescription
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Cooking.Descriptions
{
    public class FoodEffectViewDescription
    {
        // PORTED_RVA: 0x510388c
        public string Description { get; }

        // PORTED_RVA: 0x5103894
        public object[] Arguments { get; }

        // PORTED_RVA: 0x510389c
        public FoodEffectViewDescription(IDictionary<string, object> node)
        {
            Description = node.GetString("description", string.Empty);
            Arguments = node.GetObjectList("arguments").ToArray();
        }
    }
}
