// PORTED_CLASS: Assets.Core.Models.Avatar.View.MorphDescriptionView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Avatar.View
{
    public class MorphDescriptionView
    {
        // PORTED_RVA: 0x5f41194
        public string SkinId { get; private set; }

        // PORTED_RVA: 0x5f411a4
        public string NameId { get; private set; }

        // PORTED_RVA: 0x5f3ef34
        public MorphDescriptionView(IDictionary<string, object> node)
        {
            SkinId = node.GetString("skin", string.Empty);
            NameId = node.GetString("name", string.Empty);
        }
    }
}
