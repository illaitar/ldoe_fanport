// PORTED_CLASS: Assets.Core.Models.Avatar.View.DamageableArmorExtensionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Avatar.View
{
    public class DamageableArmorExtensionDescription : ExtensionControllerDescription
    {
        // PORTED_RVA: 0x5f3fe08
        public string StateId { get; }

        // PORTED_RVA: 0x5f3fe10
        public Color TintColor { get; }

        // PORTED_RVA: 0x5f3fe1c
        public string MaskTextureAddressable { get; }

        // PORTED_RVA: 0x5f3fe24
        public DamageableArmorExtensionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StateId = descrNode.GetString("state", string.Empty);
            TintColor = descrNode.GetColor("color", default);
            MaskTextureAddressable = descrNode.GetString("texture", string.Empty);
        }
    }
}
