// PORTED_CLASS: Assets.Core.Models.PcSettings.Descriptions.PcControlsSettingsDescription
using System.Collections.Generic;
using System.Linq;
using Extensions;

namespace Assets.Core.Models.PcSettings.Descriptions
{
    public class PcControlsSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cbe610
        public IDictionary<string, List<string>> UserInputContexts { get; }

        // PORTED_RVA: 0x5cbe618
        public PcControlsSettingsDescription(string id, IDictionary<string, object> controlsNode)
            : base(id, controlsNode)
        {
            IList<object> contexts = controlsNode.GetArray("action_map_contexts");
            UserInputContexts = new Dictionary<string, List<string>>(contexts.Count);
            foreach (object item in contexts)
            {
                IDictionary<string, object> mapNode = item as IDictionary<string, object>;
                string actionMap = mapNode.GetString("action_map", string.Empty);
                IList<object> contextArray = mapNode.GetArray("context");
                UserInputContexts.Add(actionMap, contextArray.Select(mapName => mapName.ToString()).ToList());
            }
        }
    }
}
