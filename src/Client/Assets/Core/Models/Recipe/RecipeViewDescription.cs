// PORTED_CLASS: Assets.Core.Models.Recipe.RecipeViewDescription
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Items;
using Client.Models.References;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using Extensions;

namespace Assets.Core.Models.Recipe
{
    public class RecipeViewDescription : global::Assets.Core.Models.Description.Description
    {
        public ItemDescription ItemDescription { get; }
        public InventoryStackView StackViewDescription { get; }
        public int Order { get; }
        public HashSet<string> Categories { get; }
        public IRewardPreviewDescription Preview { get; }

        // PORTED_RVA: 0x5c47364
        public RecipeViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            string itemId = descrNode.GetString("item_id");
            ItemDescription = References.Instance.Items[itemId];
            StackViewDescription = References.Instance.InventoryStackViews[itemId];
            Order = descrNode.GetInt("order_id");
            Categories = descrNode.GetHashSetString("categories");
            Preview = BuildTypedDescription<IRewardPreviewDescription>(descrNode.TryGetNode("preview"));
        }
    }
}
