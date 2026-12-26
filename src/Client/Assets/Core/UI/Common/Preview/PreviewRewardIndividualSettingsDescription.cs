using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.UI.Common.Preview
{
    public class PreviewRewardIndividualSettingsDescription : Description
    {
        // PORTED_RVA: 0x53ef5b0
        public HashSet<string> ShowExceptions { get; }

        // PORTED_RVA: 0x53ef5b8
        public HashSet<string> HideExceptions { get; }

        // PORTED_RVA: 0x53ef5c0
        public IReadOnlyDictionary<string, float> Scales { get; }

        // PORTED_RVA: 0x53ef5c8
        public PreviewRewardIndividualSettingsDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            ShowExceptions = descrNode.GetHashSetString("show_exceptions");
            HideExceptions = descrNode.GetHashSetString("hide_exceptions");
            Dictionary<string, float> scales = new Dictionary<string, float>();
            IDictionary<string, object> scaleNode = descrNode.TryGetNode("scale");
            if (scaleNode != null)
            {
                foreach (string key in scaleNode.Keys)
                {
                    scales[key] = scaleNode.GetFloat(key);
                }
            }
            Scales = scales;
        }
    }
}
