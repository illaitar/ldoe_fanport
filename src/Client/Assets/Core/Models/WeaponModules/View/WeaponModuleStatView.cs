// PORTED_CLASS: Assets.Core.Models.WeaponModules.View.WeaponModuleStatView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.WeaponModules.View
{
    public class WeaponModuleStatView
    {
        public string Name { get; private set; }
        public string TextAmount { get; private set; }
        public string WeaponAmountId { get; private set; }
        public float Value { get; private set; }
        public float MaxValue { get; private set; }

        // PORTED_RVA: 0x5b77660
        public WeaponModuleStatView(IDictionary<string, object> node)
        {
            Name = node.GetString("name");
            TextAmount = node.GetString("text_amount");
            WeaponAmountId = node.GetString("weapon_amount_id");
            Value = node.GetFloat("value");
            MaxValue = node.GetFloat("max_value");
        }
    }
}
