// PORTED_CLASS: Assets.Core.Game.Dialogs.Customization.CustomizationStatViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Customization
{
    public class CustomizationStatViewDescription
    {
        // PORTED_RVA: 0x52100f0
        // PORTED_RVA: 0x52100f8
        public string Stat { get; private set; }

        // PORTED_RVA: 0x5210100
        // PORTED_RVA: 0x5210108
        public List<int> Keys { get; private set; }

        // PORTED_RVA: 0x5210110
        public CustomizationStatViewDescription(IDictionary<string, object> node)
        {
            Stat = node.GetString("stat", string.Empty);
            Keys = node.GetIntList("list");
        }
    }
}
