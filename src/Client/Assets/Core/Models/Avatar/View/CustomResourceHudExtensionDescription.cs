// PORTED_CLASS: Assets.Core.Models.Avatar.View.CustomResourceHudExtensionDescription
using System.Collections.Generic;
using Assets.Core.Models.Resources.Description.ResourceProviders;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public sealed class CustomResourceHudExtensionDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f3fc7c
        public string HudIcon { get; }

        // PORTED_RVA: 0x5f3fc84
        public IResourceProviderDescription ResourceId { get; }

        // PORTED_RVA: 0x5f3fc8c
        public CustomResourceHudExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            HudIcon = descrNode.GetString("hud_icon", string.Empty);
            ResourceId = BuildTypedDescription<IResourceProviderDescription>(new object[] { descrNode.GetValue<object>("resource_id") });
        }
    }
}
