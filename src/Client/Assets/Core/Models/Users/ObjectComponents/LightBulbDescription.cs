// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.LightBulbDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class LightBulbDescription
    {
        // PORTED_RVA: 0x5fb0ca4
        public string Resource { get; }

        // PORTED_RVA: 0x5fb0cac
        public string Trigger { get; }

        // PORTED_RVA: 0x5fb0cb4
        public LightBulbDescription(IDictionary<string, object> rawBulb)
        {
            Resource = rawBulb.GetString("resource", string.Empty);
            Trigger = rawBulb.GetString("trigger", string.Empty);
        }
    }
}
