// PORTED_CLASS: Assets.Core.Models.Resources.DynamicResource.DynamicResourceModifier
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.DynamicResource
{
    public readonly struct DynamicResourceModifier
    {
        public enum Type
        {
            Additive = 0,
            Multiplicative = 1,
        }

        public readonly Type TargetType;
        public readonly double Amount;
        public readonly bool HiddenInUi;

        // PORTED_RVA: 0x5c39c0c
        public DynamicResourceModifier(Type targetType, double amount, bool hiddenInUi = false)
        {
            TargetType = targetType;
            Amount = amount;
            HiddenInUi = hiddenInUi;
        }

        // PORTED_RVA: 0x5c39c1c
        public DynamicResourceModifier(IDictionary<string, object> node)
        {
            Amount = node.GetDouble("amount", 0.0);
            HiddenInUi = node.GetBool("hidden_in_ui", false);
            string type = node.GetString("type", "");
            TargetType = type == "additive"
                ? Type.Additive
                : type == "multiplicative" ? Type.Multiplicative : Type.Additive;
        }
    }
}
