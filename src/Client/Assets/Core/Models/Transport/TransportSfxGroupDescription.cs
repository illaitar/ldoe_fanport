// PORTED_CLASS: Assets.Core.Models.Transport.TransportSfxGroupDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Transport
{
    public sealed class TransportSfxGroupDescription : Description.Description
    {
        // PORTED_RVA: 0x5b90e30
        public HashSet<string> Default { get; }

        // PORTED_RVA: 0x5b90e38
        public Dictionary<string, HashSet<string>> OverrideByPaintPattern { get; }

        // PORTED_RVA: 0x5b8fde8
        public TransportSfxGroupDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Default = descrNode.GetHashSetString("default");
            OverrideByPaintPattern = CreateOverrideByPaintPattern(descrNode.TryGetNode("override_by_paint_pattern"));

            // PORTED_RVA: 0x5b90e40
            static Dictionary<string, HashSet<string>> CreateOverrideByPaintPattern(IDictionary<string, object> node)
            {
                Dictionary<string, HashSet<string>> result = new Dictionary<string, HashSet<string>>(node.Count);
                foreach (string key in node.Keys)
                {
                    result[key] = node.GetHashSetString(key);
                }
                return result;
            }
        }
    }
}
