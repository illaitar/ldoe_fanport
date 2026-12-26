// PORTED_CLASS: Assets.Core.Models.Location.LocationShaderVariantOverrideDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationShaderVariantOverrideDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cfd9ec
        public string Shader { get; }
        // PORTED_RVA: 0x5cfd9f4
        public string[] Keywords { get; }
        // PORTED_RVA: 0x5cfd9fc
        public int PassType { get; }

        // PORTED_RVA: 0x5cfda04
        public LocationShaderVariantOverrideDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Shader = descrNode.GetString("shader", string.Empty);
            List<string> keywords = descrNode.GetStringList("keywords");
            Keywords = new string[keywords.Count];
            for (int i = 0; i < keywords.Count; i++)
            {
                Keywords[i] = keywords[i];
            }
            PassType = descrNode.GetInt("pass_type", 0);
        }
    }
}
