// PORTED_CLASS: Assets.Core.Models.Builder.BuilderCategories.Descriptions.EmptyBuilderItemsPlaceholderDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.BuilderCategories.Descriptions
{
    public class EmptyBuilderItemsPlaceholderDescription : Description.Description
    {
        // PORTED_RVA: 0x5f34e2c
        public bool PlaceholderEnabled { get; }
        // PORTED_RVA: 0x5f34e34
        public string PlaceholderDescription { get; }

        // PORTED_RVA: 0x5f34e3c
        public EmptyBuilderItemsPlaceholderDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            PlaceholderEnabled = descrNode.GetBool("placeholder_enabled", false);
            PlaceholderDescription = descrNode.GetString("placeholder_description", string.Empty);
        }
    }
}
