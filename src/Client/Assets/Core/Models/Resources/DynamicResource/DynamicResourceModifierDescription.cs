// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.DynamicResourceModifierDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public sealed class DynamicResourceModifierDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5c39d54
        public string Resource { get; }

        // PORTED_RVA: 0x5c39d5c
        public DynamicResourceModifier.Type ModifierType { get; }

        // PORTED_RVA: 0x5c39d64
        public double ModifierAmount { get; }

        // PORTED_RVA: 0x5c39d6c
        public bool HiddenInUi { get; }

        // PORTED_RVA: 0x5c39d74
        public DynamicResourceModifierDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Resource = descrNode.GetString("resource", "");
            string modifierType = descrNode.GetString("modifier_type", "add");
            if (modifierType == "add")
            {
                ModifierType = DynamicResourceModifier.Type.Additive;
            }
            else if (modifierType == "mult")
            {
                ModifierType = DynamicResourceModifier.Type.Multiplicative;
            }
            else
            {
                throw new ArgumentException();
            }
            ModifierAmount = descrNode.GetDouble("modifier_amount", 0.0);
            HiddenInUi = descrNode.GetBool("hidden_in_ui", false);
        }
    }
}
